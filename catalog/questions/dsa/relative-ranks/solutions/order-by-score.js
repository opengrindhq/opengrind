function findRelativeRanks(score) {
    const medals = ["Gold Medal", "Silver Medal", "Bronze Medal"];
    // Each athlete's index goes with the score, so the labels can be written back to the right entry.
    const order = score.map((_, i) => i).sort((a, b) => score[b] - score[a]);
    const answer = new Array(score.length).fill("");
    for (let place = 1; place <= order.length; place++) {
        const i = order[place - 1];
        answer[i] = place <= 3 ? medals[place - 1] : String(place);
    }
    return answer;
}
