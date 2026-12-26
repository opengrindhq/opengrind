function findRelativeRanks(score) {
    const medals = ["Gold Medal", "Silver Medal", "Bronze Medal"];
    const remaining = score.map((_, i) => i); // the athletes with no label yet
    const answer = new Array(score.length).fill("");
    for (let place = 1; place <= score.length; place++) {
        let at = 0; // where the best athlete sits in remaining
        for (let j = 1; j < remaining.length; j++) {
            if (score[remaining[j]] > score[remaining[at]]) at = j;
        }
        const best = remaining[at];
        remaining.splice(at, 1);
        answer[best] = place <= 3 ? medals[place - 1] : String(place);
    }
    return answer;
}
