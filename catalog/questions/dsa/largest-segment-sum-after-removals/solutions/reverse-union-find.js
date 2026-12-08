/**
 * @param {number[]} nums
 * @param {number[]} removeQueries
 * @return {number[]}
 */
function maximumSegmentSum(nums, removeQueries) {
    const n = nums.length;
    const parent = Array.from({length: n}, (_, i) => i);
    const total = new Array(n).fill(0);  // the sum of a group, kept at its root
    const present = new Array(n).fill(false);

    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    const answer = new Array(n).fill(0);
    let best = 0;
    for (let i = n - 1; i >= 0; i--) {
        // The present elements are exactly the ones removed after query i.
        answer[i] = best;
        const j = removeQueries[i];
        present[j] = true;
        total[j] = nums[j];
        best = Math.max(best, total[j]);
        for (const k of [j - 1, j + 1]) {
            if (k >= 0 && k < n && present[k]) {
                const a = find(j), b = find(k);
                if (a !== b) {
                    const merged = total[a] + total[b];
                    parent[a] = b;
                    total[b] = merged;
                    best = Math.max(best, merged);
                }
            }
        }
    }
    return answer;
}
