function findRate(principal, difference) {
    for (let rate = 1; rate <= 100; rate++) {
        // Simple interest charges this much in both years.
        const firstYear = principal * rate / 100;
        // Compound interest charges its second year on the larger amount.
        const secondYear = (principal + firstYear) * rate / 100;
        const extra = secondYear - firstYear;
        // The extra has at most 4 decimals, so a real miss is at least 0.0001.
        if (Math.abs(extra - difference) < 0.00005) {
            return rate;
        }
    }
    return -1;
}
