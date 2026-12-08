function mostVisited(n, rounds) {
    const start = rounds[0];
    const end = rounds[rounds.length - 1];
    const result = [];
    if (start <= end) {
        for (let s = start; s <= end; s++) result.push(s);
        return result;
    }
    for (let s = 1; s <= end; s++) result.push(s);
    for (let s = start; s <= n; s++) result.push(s);
    return result;
}
