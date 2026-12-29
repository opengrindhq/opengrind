function closestTarget(words, target, startIndex) {
    const n = words.length;
    let best = -1;
    for (const step of [1, -1]) {
        for (let moves = 0; moves < n; moves++) {
            const at = (startIndex + step * moves + n) % n;
            if (words[at] === target) {
                if (best === -1 || moves < best) {
                    best = moves;
                }
                break;
            }
        }
    }
    return best;
}
