function minCashFlow(money) {
    const n = money.length;
    const balance = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            balance[i] -= money[i][j];
            balance[j] += money[i][j];
        }
    }
    let total = 0;
    for (const b of balance) {
        if (b > 0) total += b;
    }
    return total;
}
