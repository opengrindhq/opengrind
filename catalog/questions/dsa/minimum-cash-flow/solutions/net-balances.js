function minCashFlow(money) {
    const n = money.length;
    const balance = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            // Person i owes person j: out of one balance, into the other.
            balance[i] -= money[i][j];
            balance[j] += money[i][j];
        }
    }
    let total = 0;
    for (let person = 0; person < n; person++) {
        if (balance[person] > 0) total += balance[person];
    }
    return total;
}
