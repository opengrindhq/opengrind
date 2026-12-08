/**
 * @param {string} s
 * @return {number}
 */
function minCut(s) {
    const n = s.length;
    // cuts[r] is the fewest cuts that split the first r + 1 letters into palindromes.
    const cuts = [];
    for (let r = 0; r < n; r++) {
        cuts.push(r);
    }
    for (let center = 0; center < n; center++) {
        for (let side = 0; side < 2; side++) {
            let left = center, right = center + side;
            while (left >= 0 && right < n && s[left] === s[right]) {
                // s[left..right] is a palindrome, so it can be the last piece.
                const cost = left === 0 ? 0 : cuts[left - 1] + 1;
                cuts[right] = Math.min(cuts[right], cost);
                left--;
                right++;
            }
        }
    }
    return cuts[n - 1];
}
