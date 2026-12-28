/**
 * @param {string} s
 * @param {number} t
 * @return {number}
 */
function lengthAfterTransformations(s, t) {
    const MOD = 1000000007;
    // ways[i]: how many letters one z has become after i steps.
    const ways = new Array(t + 1).fill(0);
    ways[0] = 1;
    for (let i = 1; i <= t; i++) {
        if (i <= 25) {
            // The z has split into a and b, and neither has had time to split again.
            ways[i] = 2;
        } else {
            // The a is a z again after 26 steps in all, the b after 25.
            const leftA = i - 26;
            const leftB = i - 25;
            const fromA = ways[leftA];
            const fromB = ways[leftB];
            const made = (fromA + fromB) % MOD;
            ways[i] = made;
        }
    }

    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;

    let total = 0;
    for (let c = 0; c < 26; c++) {
        const count = counts[c];
        if (count === 0) continue;
        const letter = String.fromCharCode(97 + c);
        const stepsToZ = "z".charCodeAt(0) - letter.charCodeAt(0);
        const left = t - stepsToZ;
        // A letter that never reaches z is still one letter.
        const length = left >= 0 ? ways[left] : 1;
        const added = count * length;
        total = (total + added) % MOD;
    }
    return total;
}
