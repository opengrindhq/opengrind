function countPending(managers, statuses) {
    const counts = new Map();
    for (let i = 0; i < managers.length; i++) {
        const add = statuses[i] === "pending" ? 1 : 0;
        counts.set(managers[i], (counts.get(managers[i]) || 0) + add);
    }
    return [...counts.keys()].sort().map((m) => `${m}:${counts.get(m)}`);
}
