/**
 * @param {number[]} arr
 * @param {number} k
 * @return {number[]}
 */
function kthSmallestPrimeFraction(arr, k) {
    const n = arr.length;
    // Returns [count, bestTop, bestBottom] for the fractions at most x. bestTop is 0 when there is none.
    const countAtMost = (x) => {
        let count = 0, bestTop = 0, bestBottom = 1;
        let j = 1;  // never moves back: a bigger top needs a bigger bottom
        for (let i = 0; i < n - 1; i++) {
            j = Math.max(j, i + 1);
            // A larger bottom makes the fraction smaller, so move j right until it is at most x.
            while (j < n && arr[i] > x * arr[j]) j++;
            count += n - j;
            if (j < n && (bestTop === 0 || arr[i] * bestBottom > bestTop * arr[j])) {
                bestTop = arr[i];
                bestBottom = arr[j];
            }
        }
        return [count, bestTop, bestBottom];
    };
    let lo = 0, hi = 1;
    for (let round = 0; round < 100; round++) {
        const mid = (lo + hi) / 2;
        if (countAtMost(mid)[0] >= k) hi = mid;  // the answer is at most mid
        else lo = mid;                           // the answer is above mid
    }
    const last = countAtMost(hi);
    return [last[1], last[2]];
}
