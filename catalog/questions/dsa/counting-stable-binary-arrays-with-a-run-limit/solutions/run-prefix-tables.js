/**
 * @param {number} zero
 * @param {number} one
 * @param {number} limit
 * @return {number}
 */
function numberOfStableArrays(zero, one, limit) {
    const MOD = 1000000007;
    const table = () => Array.from({ length: zero + 1 }, () => new Array(one + 1).fill(0));
    // end0[i][j]: arrays with i zeros and j ones that end in 0; end1 likewise for 1.
    // open0 and open1 add the empty start, so a run can begin the array.
    const end0 = table(), end1 = table(), open0 = table(), open1 = table();
    // col1[i][j]: sum of open1[x][j] for x <= i; row0[i][j]: sum of open0[i][y] for y <= j.
    const col1 = table(), row0 = table();
    for (let i = 0; i <= zero; i++) {
        for (let j = 0; j <= one; j++) {
            if (i === 0 && j === 0) {
                open0[0][0] = 1;
                open1[0][0] = 1;
            } else {
                if (i >= 1) {
                    const m = Math.min(limit, i);
                    const below = i - 1 - m >= 0 ? col1[i - 1 - m][j] : 0;
                    end0[i][j] = (((col1[i - 1][j] - below) % MOD) + MOD) % MOD;
                }
                if (j >= 1) {
                    const m = Math.min(limit, j);
                    const below = j - m - 1 >= 0 ? row0[i][j - m - 1] : 0;
                    end1[i][j] = (((row0[i][j - 1] - below) % MOD) + MOD) % MOD;
                }
                open0[i][j] = end0[i][j];
                open1[i][j] = end1[i][j];
            }
            col1[i][j] = ((i > 0 ? col1[i - 1][j] : 0) + open1[i][j]) % MOD;
            row0[i][j] = ((j > 0 ? row0[i][j - 1] : 0) + open0[i][j]) % MOD;
        }
    }
    return (end0[zero][one] + end1[zero][one]) % MOD;
}
