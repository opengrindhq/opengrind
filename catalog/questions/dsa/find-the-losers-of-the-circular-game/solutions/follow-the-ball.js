/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function circularGameLosers(n, k) {
    const received = new Array(n).fill(false);
    let pos = 0;
    received[pos] = true;
    for (let turn = 1; ; turn++) {
        pos = (pos + turn * k) % n;
        if (received[pos]) break;
        received[pos] = true;
    }
    const losers = [];
    for (let i = 0; i < n; i++) {
        if (!received[i]) losers.push(i + 1);
    }
    return losers;
}
