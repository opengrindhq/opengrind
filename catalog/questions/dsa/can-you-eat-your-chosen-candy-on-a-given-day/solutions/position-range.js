function canEat(candiesCount, queries) {
    const prefix = [0]; // prefix[t] is how many candies come before type t
    for (let i = 0; i < candiesCount.length; i++) {
        const before = prefix[i];
        const through = before + candiesCount[i];
        prefix.push(through);
    }
    const answer = [];
    for (const [favoriteType, favoriteDay, dailyCap] of queries) {
        const first = prefix[favoriteType];
        const after = prefix[favoriteType + 1]; // the next type starts here
        const last = after - 1;
        const nearest = favoriteDay; // one candy a day
        const furthest = (favoriteDay + 1) * dailyCap - 1; // the full cap every day
        answer.push(nearest <= last && first <= furthest);
    }
    return answer;
}
