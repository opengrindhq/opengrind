/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[][]} queries
 * @return {number[]}
 */
function maximumSumQueries(nums1, nums2, queries) {
    const n = nums1.length, q = queries.length;
    const ys = [...new Set(nums2)].sort((a, b) => a - b);
    const m = ys.length;
    const lowerBound = (target) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ys[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    // Fenwick tree over places: the highest second value has place 1, so a threshold keeps places 1 to last.
    const tree = new Array(m + 1).fill(-1);
    const byFirst = Array.from({ length: n }, (_, j) => j).sort((a, b) => nums1[b] - nums1[a]);
    const order = Array.from({ length: q }, (_, i) => i).sort((a, b) => queries[b][0] - queries[a][0]);
    const answer = new Array(q).fill(-1);
    let p = 0;
    for (const i of order) {
        const [x, y] = queries[i];
        while (p < n && nums1[byFirst[p]] >= x) {
            const j = byFirst[p];
            const value = nums1[j] + nums2[j];
            const place = m - lowerBound(nums2[j]);
            for (let pos = place; pos <= m; pos += pos & -pos) {
                if (tree[pos] < value) tree[pos] = value;
            }
            p++;
        }
        let best = -1;
        const last = m - lowerBound(y);
        for (let pos = last; pos > 0; pos -= pos & -pos) {
            if (tree[pos] > best) best = tree[pos];
        }
        answer[i] = best;
    }
    return answer;
}
