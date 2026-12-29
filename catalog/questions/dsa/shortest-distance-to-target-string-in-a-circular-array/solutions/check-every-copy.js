function closestTarget(words, target, startIndex) {
    const n = words.length;
    let best = -1;
    for (let i = 0; i < n; i++) {
        if (words[i] === target) {
            const gap = Math.abs(i - startIndex);
            const around = n - gap;
            const d = Math.min(gap, around);
            if (best === -1 || d < best) {
                best = d;
            }
        }
    }
    return best;
}
