function runningBalance(transactions, index) {
    let balance = 0;
    for (let i = 0; i <= index; i++) {
        balance += transactions[i];
    }
    return balance;
}
