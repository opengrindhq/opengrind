function countPatternMatches(low, high) {
    return countUpto(high) - countUpto(low - 1);
}

function countUpto(n) {
    const trans = [[0, 1], [2, 1], [0, 3], [3, 3]];
    const bits = 60;
    const ways = [];
    for (let k = 0; k <= bits; k++) ways.push([0, 0, 0, 0]);
    ways[0][3] = 1;
    for (let k = 1; k <= bits; k++)
        for (let s = 0; s < 4; s++)
            ways[k][s] = ways[k - 1][trans[s][0]] + ways[k - 1][trans[s][1]];
    let total = 0;
    let state = 0;
    for (let i = bits - 1; i >= 0; i--) {
        if (Math.floor(n / 2 ** i) % 2 === 1) {
            total += ways[i][trans[state][0]];
            state = trans[state][1];
        } else {
            state = trans[state][0];
        }
    }
    if (state === 3) total++;
    return total;
}
