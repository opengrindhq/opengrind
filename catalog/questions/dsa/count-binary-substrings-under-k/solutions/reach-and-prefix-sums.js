/**
 * @param {string} s
 * @param {number} k
 * @param {number[][]} queries
 * @return {number[]}
 */
function countKConstraintSubstrings(s, k, queries) {
    const n = s.length;
    // reach[i]: the furthest end where s[i..reach[i]] has at most k zeros or at most k ones.
    const reach = new Array(n).fill(0);
    let zeros = 0, ones = 0, end = -1;
    for (let start = 0; start < n; start++) {
        while (end + 1 < n) {
            const nz = zeros + (s[end + 1] === '0' ? 1 : 0);
            const no = ones + (s[end + 1] === '1' ? 1 : 0);
            if (Math.min(nz, no) > k) break;
            zeros = nz;
            ones = no;
            end++;
        }
        reach[start] = end;
        if (s[start] === '0') zeros--;
        else ones--;
    }

    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        const count = reach[i] - i + 1;
        prefix[i + 1] = prefix[i] + count;
    }

    // First index whose reach is at least x. Reach never decreases as the start moves right.
    const lowerBound = (x) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (reach[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };

    return queries.map(([left, right]) => {
        const firstFull = Math.max(left, lowerBound(right));
        const m = right - firstFull + 1;
        const before = prefix[firstFull] - prefix[left];
        const full = (m * (m + 1)) / 2;
        const answer = before + full;
        return answer;
    });
}
