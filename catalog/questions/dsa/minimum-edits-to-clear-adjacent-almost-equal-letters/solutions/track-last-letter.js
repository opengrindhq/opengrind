/**
 * @param {string} word
 * @return {number}
 */
function removeAlmostEqualCharacters(word) {
    const letters = Array.from(word, (ch) => ch.charCodeAt(0) - 97);
    // best[c]: the fewest changes so far when this position ends up as the letter c.
    let best = new Array(26).fill(1);
    best[letters[0]] = 0;
    for (let i = 1; i < letters.length; i++) {
        const own = letters[i];
        const next = new Array(26);
        for (let c = 0; c < 26; c++) {
            // The letter before, p, must not clash with c. Keeping the word's own letter is free.
            let cheapest = Infinity;
            for (let p = 0; p < 26; p++) {
                if (Math.abs(p - c) > 1) cheapest = Math.min(cheapest, best[p]);
            }
            next[c] = cheapest + (c === own ? 0 : 1);
        }
        best = next;
    }
    return Math.min(...best);
}
