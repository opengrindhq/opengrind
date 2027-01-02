/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestPalindromicSubsequence(s, k) {
    const n = s.length;
    let best = 0;
    // Each bit of mask says whether that letter of s is kept. At least one letter always is.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const picked = [];
        let kept = "";
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                picked.push(i);
                kept += s[i];
            }
        }
        const length = kept.length;
        let cost = 0;
        let left = 0;
        let right = length - 1;
        // Pair the kept letters from the outside in, and add up what each pair costs to match.
        while (left < right) {
            const gap = Math.abs(kept.charCodeAt(left) - kept.charCodeAt(right));
            cost += Math.min(gap, 26 - gap);
            left++;
            right--;
        }
        if (cost <= k && length > best) {
            best = length;
        }
    }
    return best;
}
