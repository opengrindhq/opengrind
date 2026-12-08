function thirdInvestment(a, b, totalProfit, cShare) {
    return Math.floor(2 * cShare * (a + b) / (totalProfit - cShare));
}
