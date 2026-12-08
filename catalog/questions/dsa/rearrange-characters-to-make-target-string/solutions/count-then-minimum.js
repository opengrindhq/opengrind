/**
 * @param {string} s
 * @param {string} target
 * @return {number}
 */
function rearrangeCharacters(s, target) {
    const supply = new Array(26).fill(0);
    const need = new Array(26).fill(0);
    for (const ch of s) supply[ch.charCodeAt(0) - 97]++;
    for (const ch of target) need[ch.charCodeAt(0) - 97]++;
    let best = s.length;
    for (let i = 0; i < 26; i++) {
        if (need[i] > 0) best = Math.min(best, Math.floor(supply[i] / need[i]));
    }
    return best;
}
