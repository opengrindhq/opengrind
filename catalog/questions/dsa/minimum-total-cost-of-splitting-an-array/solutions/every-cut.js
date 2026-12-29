function minCost(nums, k) {
    const n = nums.length;
    let best = Infinity;
    // Bit i of `cuts` says whether to cut after position i, so counting up tries every way to cut.
    for (let cuts = 0; cuts < 2 ** (n - 1); cuts++) {
        const pieces = [];
        const prices = [];
        let start = 0;
        for (let end = 0; end < n; end++) {
            if (end === n - 1 || (cuts >> end) & 1) {
                const piece = nums.slice(start, end + 1);
                const repeated = piece.filter((v) => piece.indexOf(v) !== piece.lastIndexOf(v)).length;
                pieces.push(piece);
                prices.push(k + repeated);
                start = end + 1;
            }
        }
        const cost = prices.reduce((sum, price) => sum + price, 0);
        best = Math.min(best, cost);
    }
    return best;
}
