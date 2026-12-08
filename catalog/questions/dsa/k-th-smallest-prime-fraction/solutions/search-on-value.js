/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function kthSmallestPrimeFraction(arr, k) {
    // Returns [count, numerator, denominator] for the fractions at most x; numerator 0 means none.
    const scan = (x) => {
        const n = arr.length;
        let count = 0, bp = 0, bq = 1;
        let j = 1;
        for (let i = 0; i < n - 1; i++) {
            j = Math.max(j, i + 1);
            // A larger denominator makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bp === 0 || arr[i] * bq > bp * arr[j])) {
                bp = arr[i];
                bq = arr[j];
            }
        }
        return [count, bp, bq];
    };
    let lo = 0, hi = 1;
    for (let round = 0; round < 100; round++) {
        const mid = (lo + hi) / 2;
        if (scan(mid)[0] >= k) hi = mid; else lo = mid;
    }
    const s = scan(hi);
    return [s[1], s[2]];
}
