function countSquares(sizes) {
    const MOD = 1000000007n;
    const answers = [];
    for (const size of sizes) {
        const n = BigInt(size[0]), m = BigInt(size[1]);
        const shorter = n < m ? n : m;
        let total = 0n;
        for (let k = 1n; k <= shorter; k++) {
            const rows = n - k + 1n;
            const columns = m - k + 1n;
            const places = rows * columns;
            total = (total + places) % MOD;
        }
        answers.push(Number(total));
    }
    return answers;
}
