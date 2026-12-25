function maximumBeauty(items, queries) {
    const answer = [];
    for (const budget of queries) {
        let best = 0;
        for (const [price, beauty] of items) {
            if (price <= budget && beauty > best) best = beauty;
        }
        answer.push(best);
    }
    return answer;
}
