/**
 * @param {string} s
 * @return {number}
 */
function countPalindromicSubsequences(s) {
    const MOD = 1000000007;
    const n = s.length;
    // A set keeps each palindrome once, however many ways it can be made.
    const found = new Set();
    // Each bit of mask says whether that letter of s is kept. Mask 0 keeps nothing, so start at 1.
    for (let mask = 1; mask < 2 ** n; mask++) {
        let kept = "";
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) kept += s[i];
        }
        const backwards = kept.split("").reverse().join("");
        if (kept === backwards) found.add(kept);
    }
    return found.size % MOD;
}
