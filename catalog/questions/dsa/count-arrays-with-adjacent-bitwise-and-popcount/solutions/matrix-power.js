function countGreatArrays(n, m, k) {
    const MOD = 1000000007n;
    const size = m + 1;
    // Pascal's triangle: choose[a][b] is the number of ways to pick b of a places.
    const choose = Array.from({ length: size }, () => Array(size).fill(0n));
    for (let a = 0; a < size; a++) {
        choose[a][0] = 1n;
        for (let b = 1; b <= a; b++) choose[a][b] = choose[a - 1][b - 1] + choose[a - 1][b];
    }
    // paths[r][q]: ways to go from one given value with r ones to any value with q ones, `jump` places away.
    // For a jump of 1 these are its partners: share k ones, and put the other q - k where it has a 0.
    let paths = Array.from({ length: size }, () => Array(size).fill(0n));
    for (let r = 0; r < size; r++)
        for (let q = k; q < size; q++)
            paths[r][q] = choose[r][k] * choose[m - r][q - k] % MOD;
    const values = choose[m]; // how many values have r ones

    const matMul = (a, b) => {
        const res = Array.from({ length: size }, () => Array(size).fill(0n));
        for (let i = 0; i < size; i++)
            for (let mid = 0; mid < size; mid++)
                for (let j = 0; j < size; j++)
                    res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
        return res;
    };
    const matVec = (a, v) => {
        const out = [];
        for (let i = 0; i < size; i++) {
            let sum = 0n;
            for (let j = 0; j < size; j++) sum = (sum + a[i][j] * v[j]) % MOD;
            out.push(sum);
        }
        return out;
    };

    let ways = Array(size).fill(1n); // good arrays of this length that end at one given value with r ones
    let length = 1;
    let jump = 1;
    while (length < n) {
        const left = n - length;
        if (left & jump) { // this jump is one of the powers of two that add up to n - 1
            ways = matVec(paths, ways);
            length += jump;
        }
        paths = matMul(paths, paths);
        jump *= 2;
    }

    let answer = 0n;
    for (let r = 0; r < size; r++) answer += values[r] * ways[r];
    return Number(answer % MOD);
}
