function maxSatisfaction(satisfaction) {
    satisfaction.sort((a, b) => b - a);
    let runningSum = 0;
    let total = 0;
    for (const score of satisfaction) {
        // What the total gains if this dish is served before all the chosen ones.
        const newSum = runningSum + score;
        if (newSum <= 0) {
            break;
        }
        runningSum = newSum;
        total += runningSum;
    }
    return total;
}
