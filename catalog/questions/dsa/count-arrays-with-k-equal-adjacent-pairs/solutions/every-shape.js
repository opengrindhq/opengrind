function countGoodArrays(n, m, k) {
    const MOD = 1000000007;
    let total = 0;
    // copies: the k positions, from 2 to n, that repeat the value before them.
    const copies = [];
    for (let i = 0; i < k; i++) copies.push(i + 2);
    while (true) {
        // options: how many values each position can take.
        const options = new Array(n).fill(m - 1);
        options[0] = m;
        for (const position of copies) options[position - 1] = 1;
        let fills = 1;
        // At most about 10^14, so a plain number holds it exactly.
        for (const choices of options) fills = fills * choices % MOD;
        total = (total + fills) % MOD;
        // Move to the next choice of positions, or stop after the last one.
        let i = k - 1;
        while (i >= 0 && copies[i] === n - k + 1 + i) i--;
        if (i < 0) return total;
        copies[i]++;
        for (let j = i + 1; j < k; j++) copies[j] = copies[j - 1] + 1;
    }
}
