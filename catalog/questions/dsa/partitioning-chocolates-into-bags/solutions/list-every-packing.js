function countPartitions(n, k) {
    const MOD = 1000000007;
    let packings = [[]]; // each packing is a list of bags
    let count = 0;
    for (let i = 1; i <= n; i++) {
        const grown = [];
        const left = n - i; // chocolates still to come
        for (const packing of packings) {
            const bags = packing.length;
            const missing = k - bags;
            if (missing <= left) { // the chocolates still to come can open the missing bags
                for (let b = 0; b < bags; b++) {
                    const joined = packing.slice();
                    joined[b] = joined[b] + " " + i;
                    grown.push(joined);
                }
            }
            if (missing > 0) {
                grown.push([...packing, String(i)]);
            }
            count = grown.length;
        }
        packings = grown;
    }
    return count % MOD;
}
