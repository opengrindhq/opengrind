/**
 * @param {string} s
 * @return {string}
 */
function reorganizeString(s) {
    const counts = new Map(); // how many copies of each letter are left
    for (const c of s) {
        counts.set(c, (counts.get(c) || 0) + 1);
    }
    const out = [];
    while (out.length < s.length) {
        const last = out.length > 0 ? out[out.length - 1] : "";
        let best = "";
        for (const letter of counts.keys()) {
            if (letter === last || counts.get(letter) === 0) {
                continue;
            }
            if (best === "" || counts.get(letter) > counts.get(best)) {
                best = letter;
            }
        }
        if (best === "") {
            return ""; // only copies of the last letter are left
        }
        out.push(best);
        counts.set(best, counts.get(best) - 1);
    }
    return out.join("");
}
