function countSquares(sizes) {
    const MOD = 1000000007n;
    const answers = [];
    for (const size of sizes) {
        const n = BigInt(size[0]), m = BigInt(size[1]);
        const shorter = n < m ? n : m;
        const full = shorter * n * m;
        const lines = shorter * (shorter - 1n) / 2n;
        const taken = (n + m) * lines;
        const corners = (shorter - 1n) * shorter * (2n * shorter - 1n) / 6n;
        const total = full - taken + corners;
        answers.push(Number(total % MOD));
    }
    return answers;
}
