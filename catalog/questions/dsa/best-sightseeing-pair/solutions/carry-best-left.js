function maxScoreSightseeingPair(values) {
    let bestLeft = Math.max(values[0], values[1] + 1);
    let answer = values[0] + values[1] - 1;
    for (let j = 2; j < values.length; j++) {
        answer = Math.max(answer, bestLeft + values[j] - j);
        bestLeft = Math.max(bestLeft, values[j] + j);
    }
    return answer;
}
