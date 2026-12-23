/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number} k
 * @return {number[][]}
 */
function kSmallestPairs(nums1, nums2, k) {
    // A small binary heap of [total, i, j] entries: the largest sum kept sits in front.
    const best = [];
    const before = (a, b) => a[0] > b[0];
    const push = (entry) => {
        best.push(entry);
        let c = best.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (!before(best[c], best[p])) break;
            [best[c], best[p]] = [best[p], best[c]];
            c = p;
        }
    };
    const pop = () => {
        const top = best[0];
        const last = best.pop();
        if (best.length > 0) {
            best[0] = last;
            let p = 0;
            for (;;) {
                const l = 2 * p + 1, r = l + 1;
                let m = p;
                if (l < best.length && before(best[l], best[m])) m = l;
                if (r < best.length && before(best[r], best[m])) m = r;
                if (m === p) break;
                [best[p], best[m]] = [best[m], best[p]];
                p = m;
            }
        }
        return top;
    };
    const rows = Math.min(nums1.length, k);
    for (let i = 0; i < rows; i++) {
        const sums = nums2.slice(0, k).map((v) => nums1[i] + v);
        for (let j = 0; j < sums.length; j++) {
            push([sums[j], i, j]);
            if (best.length > k) {
                pop();
            }
        }
    }
    return best.map(([, i, j]) => [nums1[i], nums2[j]]);
}
