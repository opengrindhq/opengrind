/**
 * @param {string} s
 * @return {string}
 */
function frequencySort(s) {
    const out = [];
    let left = s;
    while (left.length > 0) {
        // Recount what is left, then write every copy of the most frequent character.
        const counts = new Map();
        for (const ch of left) {
            counts.set(ch, (counts.get(ch) || 0) + 1);
        }
        let best = left[0];
        for (const [ch, copies] of counts) {
            if (copies > counts.get(best)) {
                best = ch;
            }
        }
        out.push(best.repeat(counts.get(best)));
        const rest = [];
        for (const ch of left) {
            if (ch !== best) {
                rest.push(ch);
            }
        }
        left = rest.join("");
    }
    return out.join("");
}
