function parseAcceptLanguage(header) {
    const entries = [];
    for (const raw of header.split(",")) {
        const part = raw.trim();
        const semi = part.indexOf(';');
        const tag = semi < 0 ? part : part.slice(0, semi);
        const weight = semi < 0 ? 1 : parseFloat(part.slice(semi + 3));
        if (weight > 0) {
            entries.push([weight, tag]);
        }
    }
    entries.sort((x, y) => y[0] - x[0]);
    return entries.map((e) => e[1]);
}
