/**
 * @param {string} s
 * @return {string}
 */
function sortVowels(s) {
    const order = "AEIOUaeiou"; // in code order: uppercase letters come before lowercase ones
    const counts = new Map();
    for (const v of order) counts.set(v, 0);
    for (const ch of s) {
        if (counts.has(ch)) counts.set(ch, counts.get(ch) + 1);
    }
    // Each vowel, in code order, repeated as many times as it appeared.
    let pool = "";
    for (const v of order) pool += v.repeat(counts.get(v));
    let taken = 0;
    const out = [];
    for (const ch of s) {
        let put = ch; // a consonant stays where it is
        if (counts.has(ch)) put = pool[taken++];
        out.push(put);
    }
    return out.join("");
}
