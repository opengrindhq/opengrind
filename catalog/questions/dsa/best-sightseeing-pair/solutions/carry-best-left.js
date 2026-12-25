function maxScoreSightseeingPair(values) {
    // The first two spots make the first pair. Carry the one with the larger rating plus position.
    let bestLeft = Math.max(values[0], values[1] + 1);
    let answer = values[0] + values[1] - 1;
    for (let j = 2; j < values.length; j++) {
        const brings = bestLeft - j; // what the carried spot still adds here: its rating minus the steps
        const score = brings + values[j];
        answer = Math.max(answer, score);
        const leftPart = values[j] + j;
        bestLeft = Math.max(bestLeft, leftPart); // only after scoring, so no spot pairs with itself
    }
    return answer;
}
