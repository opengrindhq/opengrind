function canEat(candiesCount, queries) {
    const answer = [];
    for (const [favoriteType, favoriteDay, dailyCap] of queries) {
        let first = 0;
        for (let i = 0; i < favoriteType; i++) {
            first += candiesCount[i];
        }
        const last = first + candiesCount[favoriteType] - 1;
        const nearest = favoriteDay; // one candy a day
        const furthest = (favoriteDay + 1) * dailyCap - 1; // the full cap every day
        answer.push(nearest <= last && first <= furthest);
    }
    return answer;
}
