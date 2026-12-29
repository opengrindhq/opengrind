function countSturdyWalls(height, width, bricks) {
    const MOD = 1000000007;
    // One number for each way to fill a row: bit p is set when two bricks meet p units from the left.
    const rows = [];
    function build(pos, joints) {
        if (pos === width) {
            rows.push(joints);
            return;
        }
        for (const brick of bricks) {
            const nxt = pos + brick;
            if (nxt <= width) {
                // The right end of the row is not a joint.
                const jointBit = nxt < width ? (1 << nxt) : 0;
                build(nxt, joints | jointBit);
            }
        }
    }
    build(0, 0);
    // ways[i] counts the sturdy walls of the current height whose top row is rows[i].
    let ways = rows.map(() => 1);
    for (let tall = 2; tall <= height; tall++) {
        const taller = [];
        for (const row of rows) {
            let count = 0;
            for (let under = 0; under < rows.length; under++) {
                // The rows that share no joint with this one may lie right under it.
                if ((rows[under] & row) === 0) count = (count + ways[under]) % MOD;
            }
            taller.push(count);
        }
        ways = taller;
    }
    return ways.reduce((a, b) => (a + b) % MOD, 0);
}
