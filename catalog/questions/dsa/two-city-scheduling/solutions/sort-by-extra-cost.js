function twoCitySchedCost(costs) {
    const n = costs.length / 2;
    // Start with everyone in city B, and note what moving each candidate to city A would add.
    let all_in_b = 0;
    const extra = [];
    for (const [a, b] of costs) {
        all_in_b += b;
        extra.push(a - b);
    }
    // Then make the n cheapest moves.
    const cheapest = [...extra].sort((x, y) => x - y);
    let total = all_in_b;
    for (let i = 0; i < n; i++) {
        const move = cheapest[i];
        total += move;
    }
    return total;
}
