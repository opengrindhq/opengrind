/**
 * @param {string} s
 * @param {number} k
 * @param {number[][]} queries
 * @return {number[]}
 */
function countKConstraintSubstrings(s, k, queries) {
    const answers = [];
    for (const [left, right] of queries) {
        let zeros = 0, ones = 0;
        let end = left - 1;
        let total = 0;
        for (let start = left; start <= right; start++) {
            while (end + 1 <= right) {
                const nz = zeros + (s[end + 1] === '0' ? 1 : 0);
                const no = ones + (s[end + 1] === '1' ? 1 : 0);
                if (Math.min(nz, no) > k) break;
                zeros = nz;
                ones = no;
                end++;
            }
            const count = end - start + 1;
            total += count;
            if (s[start] === '0') zeros--;
            else ones--;
        }
        answers.push(total);
    }
    return answers;
}
