function shortestCover(words, required) {
    const need = new Set(required);
    const counts = new Map();
    let covered = 0, left = 0, best = -1;
    for (let right = 0; right < words.length; right++) {
        const w = words[right];
        if (need.has(w)) {
            const c = (counts.get(w) || 0) + 1;
            counts.set(w, c);
            if (c === 1) covered++;
        }
        while (covered === need.size) {
            const length = right - left + 1;
            if (best === -1 || length < best) best = length;
            const out = words[left];
            if (need.has(out)) {
                const c = counts.get(out) - 1;
                counts.set(out, c);
                if (c === 0) covered--;
            }
            left++;
        }
    }
    return best;
}
