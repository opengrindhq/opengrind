function gardenNoAdj(n, paths) {
    const neighbours = Array.from({length: n + 1}, () => []);
    for (const [x, y] of paths) {
        neighbours[x].push(y);
        neighbours[y].push(x);
    }
    const answer = new Array(n + 1).fill(0);
    for (let garden = 1; garden <= n; garden++) {
        // Type 0 means not planted yet, so it blocks nothing.
        const taken = new Set(neighbours[garden].map((h) => answer[h]).filter((t) => t !== 0));
        for (let t = 1; t <= 4; t++) {
            if (!taken.has(t)) {
                answer[garden] = t;
                break;
            }
        }
    }
    return answer.slice(1);
}
