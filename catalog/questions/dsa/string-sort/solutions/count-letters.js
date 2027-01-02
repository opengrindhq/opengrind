/**
 * @param {string} s
 * @return {string}
 */
function sortString(s) {
    const counts = new Array(26).fill(0); // one count for each letter, a to z
    for (const ch of s) {
        const slot = ch.charCodeAt(0) - 97; // a is slot 0, z is slot 25
        counts[slot]++;
    }
    const out = [];
    for (let i = 0; i < 26; i++) {
        const letter = String.fromCharCode(97 + i);
        for (let k = 0; k < counts[i]; k++) out.push(letter);
    }
    return out.join('');
}
