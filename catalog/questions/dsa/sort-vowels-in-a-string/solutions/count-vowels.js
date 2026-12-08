/**
 * @param {string} s
 * @return {string}
 */
function sortVowels(s) {
    const order = "AEIOUaeiou";  // in code order: uppercase letters come before lowercase ones
    const counts = new Map();
    for (const v of order) counts.set(v, 0);
    for (const ch of s) {
        if (counts.has(ch)) counts.set(ch, counts.get(ch) + 1);
    }
    let sorted = "";
    for (const v of order) sorted += v.repeat(counts.get(v));
    let next = 0;
    const out = [];
    for (const ch of s) {
        out.push(counts.has(ch) ? sorted[next++] : ch);
    }
    return out.join("");
}
