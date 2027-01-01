/**
 * @param {number[][]} partners
 * @param {number[][]} jobs
 * @return {number[]}
 */
function assignJobs(partners, jobs) {
    const result = [];
    for (const [s, e] of jobs) {
        let answer = -1;
        for (let i = 0; i < partners.length; i++) {
            const [start, end] = partners[i];
            if (start <= s && e <= end) {
                answer = i;
                break;
            }
        }
        result.push(answer);
    }
    return result;
}
