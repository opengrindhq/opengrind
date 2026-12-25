/**
 * @param {string} s
 * @param {number[]} shifts
 * @return {string}
 */
function shiftingLetters(s, shifts) {
    const out = s.split("");
    for (let i = 0; i < out.length; i++) {
        const shift = shifts[i];
        // The shift at index i moves every letter from 0 through i.
        for (let j = 0; j <= i; j++) {
            out[j] = String.fromCharCode(97 + (out[j].charCodeAt(0) - 97 + shift) % 26);
        }
    }
    return out.join("");
}
