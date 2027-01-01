/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function circularGameLosers(n, k) {
    const received = new Array(n).fill(false);  // position 0 is friend 1
    let pos = 0;
    received[pos] = true;
    for (let turn = 1; ; turn++) {
        const places = turn * k;
        const landing = pos + places;
        pos = landing % n;  // drop the whole laps
        if (received[pos]) break;
        received[pos] = true;
    }
    const losers = [];
    for (let i = 0; i < n; i++) {
        if (!received[i]) losers.push(i + 1);
    }
    return losers;
}
