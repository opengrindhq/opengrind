function underBudget(hours, budget, hourlyRate) {
    let doubledPay = 0;
    for (const worked of hours) {
        const regular = Math.min(worked, 40);
        const overtime = Math.max(worked - 40, 0);
        doubledPay += hourlyRate * (2 * regular + 3 * overtime);
    }
    return doubledPay < 2 * budget;
}
