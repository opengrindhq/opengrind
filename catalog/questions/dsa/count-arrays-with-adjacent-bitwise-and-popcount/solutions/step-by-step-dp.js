function countGreatArrays(n, m, k) {
    const MOD = 1000000007n;
    const size = m + 1;
    // Pascal's triangle: choose[a][b] is the number of ways to pick b of a places.
    const choose = Array.from({ length: size }, () => Array(size).fill(0n));
    for (let a = 0; a < size; a++) {
        choose[a][0] = 1n;
        for (let b = 1; b <= a; b++) choose[a][b] = choose[a - 1][b - 1] + choose[a - 1][b];
    }
    // partners[r][q]: how many values with q ones may sit next to one given value with r ones.
    const partners = Array.from({ length: size }, () => Array(size).fill(0n));
    for (let r = 0; r < size; r++) {
        const shared = choose[r][k]; // which k of its ones both values have
        const free = m - r; // the places where it has a 0
        for (let q = k; q < size; q++) partners[r][q] = shared * choose[free][q - k];
    }

    const values = choose[m]; // how many values have r ones
    let ways = Array(size).fill(1n); // good arrays of this length that end at one given value with r ones
    for (let length = 2; length <= n; length++) {
        const before = ways;
        ways = Array(size).fill(0n);
        for (let r = 0; r < size; r++) {
            let total = 0n;
            for (let q = 0; q < size; q++) total += partners[r][q] * before[q];
            ways[r] = total % MOD;
        }
    }

    let answer = 0n;
    for (let r = 0; r < size; r++) answer += values[r] * ways[r];
    return Number(answer % MOD);
}
