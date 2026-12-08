function mostFrequentAdjacentPair(arr) {
    const counts = new Map();
    let bestPair = null;
    let best = 0;
    for (let i = 0; i + 1 < arr.length; i++) {
        const key = `${arr[i]},${arr[i + 1]}`;
        const c = (counts.get(key) || 0) + 1;
        counts.set(key, c);
        if (c > best) {
            best = c;
            bestPair = [arr[i], arr[i + 1]];
        }
    }
    return bestPair;
}
