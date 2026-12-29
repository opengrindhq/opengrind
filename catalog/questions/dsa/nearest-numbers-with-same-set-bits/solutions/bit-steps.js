/**
 * @param {number} n
 * @return {number[]}
 */
function nearestSameBits(n) {
    // Next number (Gosper's hack): adding the lowest 1 moves one 1 up; low holds the 1s to put back at the right end.
    const c = n & -n;
    const r = n + c;
    const changed = r ^ n;
    const low = Math.floor((changed >> 2) / c);
    const nxt = r | low;

    // Previous number: from the right, find the first 1 that fits below its place with all the 1s to its right.
    let prev = -1;
    let ones = 0;
    for (let i = 0; i <= 30; i++) {
        if (((n >> i) & 1) === 0) continue;
        ones++;
        if (ones <= i) {
            const high = (n >> (i + 1)) << (i + 1);
            const packed = (1 << i) - (1 << (i - ones));
            prev = high | packed;
            break;
        }
    }
    return [nxt, prev];
}
