/**
 * @param {string} s
 * @return {number}
 */
function minOperationsToSort(s) {
    const MOD = 1000000007;
    const goal = [...s].sort().join("");
    let moves = 0;
    while (s !== goal) {
        let i = s.length - 1;
        while (s[i] >= s[i - 1]) i--; // the last drop: a letter smaller than the one just before it
        const high = s[i - 1];
        let j = i;
        while (j + 1 < s.length && s[j + 1] < high) j++; // the last letter of the stretch smaller than high
        const low = s[j];
        const front = s.slice(0, i - 1);
        const tail = s.slice(i, j) + high + s.slice(j + 1); // high and low have changed places
        s = front + low + [...tail].reverse().join("");
        moves++;
    }
    return moves % MOD;
}
