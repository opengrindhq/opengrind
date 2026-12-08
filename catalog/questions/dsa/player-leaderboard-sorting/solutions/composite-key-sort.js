function sortLeaderboard(names, scores) {
    const order = names.map((_, i) => i);
    order.sort((a, b) => {
        if (scores[a] !== scores[b]) return scores[b] - scores[a];
        return names[a] < names[b] ? -1 : names[a] > names[b] ? 1 : 0;
    });
    return order.map(i => `${names[i]} ${scores[i]}`);
}
