/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getPermutation(n, k) {
    function nextArrangement(a) {
        let i = a.length - 2;
        while (a[i] >= a[i + 1]) i--; // the rightmost digit with a larger one after it
        let j = a.length - 1;
        while (a[j] <= a[i]) j--; // the smallest larger digit to its right
        [a[i], a[j]] = [a[j], a[i]];
        for (let lo = i + 1, hi = a.length - 1; lo < hi; lo++, hi--) {
            [a[lo], a[hi]] = [a[hi], a[lo]];
        }
    }

    const arrangement = [];
    for (let digit = 1; digit <= n; digit++) arrangement.push(digit);
    for (let position = 2; position <= k; position++) {
        nextArrangement(arrangement);
    }
    return arrangement.join("");
}
