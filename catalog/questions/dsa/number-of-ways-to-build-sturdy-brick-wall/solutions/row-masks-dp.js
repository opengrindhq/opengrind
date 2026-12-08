function countSturdyWalls(height, width, bricks) {
    const MOD = 1000000007;
    const rows = [];
    function build(pos, gaps) {
        if (pos === width) {
            rows.push(gaps);
            return;
        }
        for (const brick of bricks) {
            const nxt = pos + brick;
            if (nxt > width) continue;
            const gapBit = nxt < width ? (1 << nxt) : 0;
            build(nxt, gaps | gapBit);
        }
    }
    build(0, 0);
    let ways = rows.map(() => 1);
    for (let step = 1; step < height; step++) {
        ways = rows.map((row) => {
            let sum = 0;
            for (let j = 0; j < rows.length; j++) {
                if ((rows[j] & row) === 0) sum = (sum + ways[j]) % MOD;
            }
            return sum;
        });
    }
    return ways.reduce((a, b) => (a + b) % MOD, 0);
}
