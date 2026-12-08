function brightestPosition(positions, ranges) {
    const changes = new Map();
    for (let i = 0; i < positions.length; i++) {
        const start = positions[i] - ranges[i];
        const end = positions[i] + ranges[i] + 1;
        changes.set(start, (changes.get(start) || 0) + 1);
        changes.set(end, (changes.get(end) || 0) - 1);
    }
    const keys = [...changes.keys()].sort((a, b) => a - b);
    let count = 0, best = -1, answer = 0;
    for (const x of keys) {
        count += changes.get(x);
        if (count > best) {
            best = count;
            answer = x;
        }
    }
    return answer;
}
