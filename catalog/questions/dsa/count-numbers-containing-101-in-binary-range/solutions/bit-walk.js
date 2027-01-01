// States: 0 nothing useful yet, 1 ends in 1, 2 ends in 10, 3 found 101.
// MOVES[state][bit] is the state after adding that bit.
const MOVES = [[0, 1], [2, 1], [0, 3], [3, 3]];

function countPatternMatches(low, high) {
    let bits = 1;
    while (Math.floor(high / 2 ** bits) > 0) bits++;
    const ways = countWays(bits);
    const upToHigh = countUpto(high, ways);
    const belowLow = countUpto(low - 1, ways);
    return upToHigh - belowLow;
}

// ways[k][s]: how many strings of k more bits take state s to found.
function countWays(bits) {
    const ways = [];
    for (let k = 0; k < bits; k++) ways.push([0, 0, 0, 0]);
    ways[0][3] = 1;
    for (let k = 1; k < bits; k++)
        for (let s = 0; s < 4; s++)
            ways[k][s] = ways[k - 1][MOVES[s][0]] + ways[k - 1][MOVES[s][1]];
    return ways;
}

function countUpto(n, ways) {
    let total = 0;
    let state = 0;
    for (let i = ways.length - 1; i >= 0; i--) {
        // Division, because >> would cut n to 32 bits.
        const bit = Math.floor(n / 2 ** i) % 2;
        if (bit === 1) {
            // A 0 here makes a smaller number, so the i bits after it are free.
            const branch = MOVES[state][0];
            const added = ways[i][branch];
            total += added;
        }
        state = MOVES[state][bit];
    }
    if (state === 3) total++; // n itself
    return total;
}
