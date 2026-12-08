function maximumHappinessSum(happiness, k) {
    const ranked = [...happiness].sort((a, b) => b - a);
    let total = 0;
    for (let turn = 0; turn < k; turn++) {
        // The child picked on this turn has lost one point for each earlier turn.
        total += Math.max(ranked[turn] - turn, 0);
    }
    return total;
}
