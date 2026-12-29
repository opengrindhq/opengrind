function brightestPosition(positions, ranges) {
    const n = positions.length;
    const firsts = positions.map((p, i) => p - ranges[i]);
    const lasts = positions.map((p, i) => p + ranges[i]);
    let best = 0, answer = 0;
    for (const spot of firsts) {
        let count = 0;
        for (let i = 0; i < n; i++) {
            if (firsts[i] <= spot && spot <= lasts[i]) count++; // both ends are lit
        }
        if (count > best || (count === best && spot < answer)) {
            best = count;
            answer = spot;
        }
    }
    return answer;
}
