function canAliceWin(n) {
    if (n === 1) return false;
    // value[k] is the game value of an order k tree hanging from its parent. An empty tree has value 0.
    const value = new Array(n).fill(0);
    value[1] = 1;
    for (let k = 2; k < n; k++) {
        const left = value[k - 2], right = value[k - 1];
        const balance = left ^ right;
        value[k] = 1 + balance;
    }
    // The top node of the whole tree is never worth deleting, so only its two sides count.
    const left = value[n - 2], right = value[n - 1];
    const balance = left ^ right;
    const aliceWins = balance !== 0;
    return aliceWins;
}
