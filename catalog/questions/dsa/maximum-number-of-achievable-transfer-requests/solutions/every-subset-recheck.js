/**
 * @param {number} n
 * @param {number[][]} requests
 * @return {number}
 */
function maximumRequests(n, requests) {
    const m = requests.length;
    let best = 0;
    for (let mask = 0; mask < (1 << m); mask++) { // each bit of mask says whether one request is granted
        const balance = new Array(n).fill(0); // employees arriving minus employees leaving, per building
        let granted = 0;
        for (let i = 0; i < m; i++) {
            if (mask >> i & 1) {
                const [origin, target] = requests[i];
                balance[origin]--;
                balance[target]++;
                granted++;
            }
        }
        const even = balance.every((change) => change === 0); // every building is back at zero
        if (even) {
            best = Math.max(best, granted);
        }
    }
    return best;
}
