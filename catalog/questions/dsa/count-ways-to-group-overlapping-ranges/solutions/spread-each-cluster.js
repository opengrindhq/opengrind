/**
 * @param {number[][]} ranges
 * @return {number}
 */
function countWays(ranges) {
    const MOD = 1000000007;
    const n = ranges.length;
    const clusterOf = new Array(n).fill(0);  // 0 means no cluster yet
    let clusters = 0;
    let ways = 1;
    for (let first = 0; first < n; first++) {
        if (clusterOf[first] !== 0) continue;
        clusters++;
        ways = (ways * 2) % MOD;
        clusterOf[first] = clusters;
        const members = [first];
        for (const i of members) {  // members grows while we walk it
            const [start, end] = ranges[i];
            const found = [];
            for (let j = 0; j < n; j++) {
                if (clusterOf[j] === 0 && ranges[j][0] <= end && start <= ranges[j][1]) {
                    clusterOf[j] = clusters;
                    found.push(j);
                }
            }
            for (const j of found) members.push(j);
        }
    }
    return ways;
}
