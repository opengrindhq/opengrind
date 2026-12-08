function minCost(houses) {
    let total = 0, balance = 0;
    for (const h of houses) {
        balance += h;
        total += Math.abs(balance);
    }
    return total;
}
