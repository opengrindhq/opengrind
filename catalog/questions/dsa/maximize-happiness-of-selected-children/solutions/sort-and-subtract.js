function maximumHappinessSum(happiness, k) {
    const ranked = [...happiness].sort((a, b) => b - a);
    let total = 0;
    for (let turn = 0; turn < k; turn++) {
        // The child picked on this turn has lost 1 on each earlier turn, but never goes below 0.
        const worth = Math.max(ranked[turn] - turn, 0);
        total += worth;
    }
    return total;
}
