function maxSatisfaction(satisfaction) {
    satisfaction.sort((a, b) => b - a);
    let runningSum = 0;
    let total = 0;
    for (const score of satisfaction) {
        if (runningSum + score <= 0) {
            break;
        }
        runningSum += score;
        total += runningSum;
    }
    return total;
}
