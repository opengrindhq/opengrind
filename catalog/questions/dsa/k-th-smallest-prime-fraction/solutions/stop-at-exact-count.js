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
    let s = [0, 0, 1];
    while (s[0] !== k) {
        const mid = (lo + hi) / 2;
        s = countAtMost(mid);
        if (s[0] > k) hi = mid;  // the answer is at most mid
        else if (s[0] < k) lo = mid;  // the answer is above mid
    }
    // Exactly k fractions are at most mid, so the largest of them is number k.
    return [s[1], s[2]];
}
