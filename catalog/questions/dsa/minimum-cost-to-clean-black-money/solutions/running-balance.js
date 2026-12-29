function minCost(houses) {
    let total = 0, balance = 0;
    for (const h of houses) {
        balance += h;
        const crossing = Math.abs(balance);
        total += crossing;
    }
    return total;
}
