function brightestPosition(positions, ranges) {
    const changes = new Map();
    for (let i = 0; i < positions.length; i++) {
        const first = positions[i] - ranges[i];
        const dark = positions[i] + ranges[i] + 1; // the last lit spot still counts, so go one past it
        changes.set(first, (changes.get(first) || 0) + 1);
        changes.set(dark, (changes.get(dark) || 0) - 1);
    }
    const spots = [...changes.keys()].sort((a, b) => a - b);
    let count = 0, best = -1, answer = 0;
    for (const x of spots) {
        const change = changes.get(x);
        count += change;
        if (count > best) { // a tie keeps the smaller spot
            best = count;
            answer = x;
        }
    }
    return answer;
}
