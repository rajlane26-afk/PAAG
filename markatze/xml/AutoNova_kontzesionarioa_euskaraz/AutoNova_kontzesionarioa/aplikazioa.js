const GAKOA = "autonova_ibilgailuak";
let autoak = JSON.parse(localStorage.getItem(GAKOA) || "[]");

const formularioa = document.getElementById("formularioa");
const zerrenda = document.getElementById("autoZerrenda");
const hutsik = document.getElementById("hutsik");
const mezua = document.getElementById("mezua");

function gorde() {
    localStorage.setItem(GAKOA, JSON.stringify(autoak));
    erakutsiAutoak();
}

function erakutsiAutoak() {
    const bilaketa = document.getElementById("bilatu").value.toLowerCase();
    const mota = document.getElementById("motaIragazkia").value;
    const iragazitakoak = autoak.filter(autoa =>
        (autoa.marka.toLowerCase().includes(bilaketa) || autoa.modeloa.toLowerCase().includes(bilaketa)) &&
        (mota === "" || autoa.mota === mota)
    );

    zerrenda.innerHTML = "";
    hutsik.style.display = iragazitakoak.length === 0 ? "flex" : "none";

    iragazitakoak.forEach(autoa => {
        const errenkada = document.createElement("tr");
        errenkada.innerHTML = `
            <td><div class="auto-izena"><span class="auto-ikonoa">🚘</span>${ihesEgin(autoa.marka)} ${ihesEgin(autoa.modeloa)}</div></td>
            <td><span class="mota-etiketa">${ihesEgin(autoa.mota)}</span></td>
            <td>${Number(autoa.kilometrajea).toLocaleString("eu-ES")} km</td>
            <td>${autoa.urteak}</td>
            <td><button class="ezabatu" title="Ibilgailua ezabatu" aria-label="Ibilgailua ezabatu">×</button></td>`;
        errenkada.querySelector("button").addEventListener("click", () => {
            autoak = autoak.filter(elementua => elementua.id !== autoa.id);
            gorde();
        });
        zerrenda.appendChild(errenkada);
    });

    document.getElementById("autoKopurua").textContent = autoak.length;
    document.getElementById("markaKopurua").textContent = new Set(autoak.map(a => a.marka.toLowerCase())).size;
    document.getElementById("urteBerriena").textContent = autoak.length ? Math.max(...autoak.map(a => Number(a.urteak))) : "—";
}

function ihesEgin(testua) {
    return String(testua).replace(/[&<>"']/g, karakterea => ({
        "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&apos;"
    })[karakterea]);
}

formularioa.addEventListener("submit", gertaera => {
    gertaera.preventDefault();
    const urtea = Number(document.getElementById("urteak").value);
    const kilometrajea = Number(document.getElementById("kilometrajea").value);
    const unekoUrtea = new Date().getFullYear();

    if (urtea < 1900 || urtea > unekoUrtea + 1) {
        mezua.textContent = "Idatzi baliozko urte bat.";
        return;
    }
    if (!Number.isInteger(kilometrajea) || kilometrajea < 0) {
        mezua.textContent = "Kilometrajeak zenbaki osoa izan behar du, 0 edo handiagoa.";
        return;
    }

    autoak.push({
        id: Date.now() + Math.random(),
        marka: document.getElementById("marka").value.trim(),
        modeloa: document.getElementById("modeloa").value.trim(),
        mota: document.getElementById("mota").value,
        kilometrajea: kilometrajea,
        urteak: urtea
    });
    gorde();
    formularioa.reset();
    mezua.textContent = "Ibilgailua behar bezala gehitu da.";
});

document.getElementById("bilatu").addEventListener("input", erakutsiAutoak);
document.getElementById("motaIragazkia").addEventListener("change", erakutsiAutoak);

function xmlSortu() {
    const dokumentua = document.implementation.createDocument("", "autoak");
    const erroa = dokumentua.documentElement;
    erroa.setAttribute("xmlns:xsi", "http://www.w3.org/2001/XMLSchema-instance");
    erroa.setAttribute("xsi:noNamespaceSchemaLocation", "autoak.xsd");

    autoak.forEach(autoa => {
        const elementua = dokumentua.createElement("autoa");
        elementua.setAttribute("mota", autoa.mota);
        for (const [izena, balioa] of [
            ["marka", autoa.marka],
            ["modeloa", autoa.modeloa],
            ["kilometrajea", autoa.kilometrajea],
            ["urteak", autoa.urteak]
        ]) {
            const azpielementua = dokumentua.createElement(izena);
            azpielementua.textContent = balioa;
            elementua.appendChild(azpielementua);
        }
        erroa.appendChild(elementua);
    });
    return new XMLSerializer().serializeToString(dokumentua);
}

function deskargatu(izena, edukia, mota) {
    const fitxategia = new Blob([edukia], { type: mota });
    const url = URL.createObjectURL(fitxategia);
    const esteka = document.createElement("a");
    esteka.href = url;
    esteka.download = izena;
    esteka.click();
    URL.revokeObjectURL(url);
}

document.getElementById("esportatu").addEventListener("click", () => {
    deskargatu("prueba.xml", '<?xml version="1.0" encoding="UTF-8"?>\n' + xmlSortu(), "application/xml");
});

document.getElementById("inportatu").addEventListener("change", async gertaera => {
    const fitxategia = gertaera.target.files[0];
    if (!fitxategia) return;
    try {
        const testua = await fitxategia.text();
        const xml = new DOMParser().parseFromString(testua, "application/xml");
        if (xml.querySelector("parsererror") || xml.documentElement.tagName !== "autoak") {
            throw new Error("XML fitxategiak ez du egitura zuzena.");
        }
        const berriak = [...xml.getElementsByTagName("autoa")].map(elementua => {
            const irakurri = izena => elementua.getElementsByTagName(izena)[0]?.textContent?.trim();
            const autoa = {
                id: Date.now() + Math.random(),
                mota: elementua.getAttribute("mota"),
                marka: irakurri("marka"),
                modeloa: irakurri("modeloa"),
                kilometrajea: Number(irakurri("kilometrajea")),
                urteak: Number(irakurri("urteak"))
            };
            if (!autoa.mota || !autoa.marka || !autoa.modeloa ||
                !Number.isInteger(autoa.kilometrajea) || autoa.kilometrajea < 0 ||
                !Number.isInteger(autoa.urteak) || autoa.urteak < 1900) {
                throw new Error("Ibilgailu batek datu okerrak edo osatugabeak ditu.");
            }
            return autoa;
        });
        autoak = berriak;
        gorde();
        mezua.textContent = "XML fitxategia behar bezala inportatu da.";
    } catch (errorea) {
        mezua.textContent = "Ezin izan da inportatu: " + errorea.message;
    }
    gertaera.target.value = "";
});

erakutsiAutoak();
