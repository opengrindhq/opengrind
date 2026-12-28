function shortestCover(words, required) {
    const counts = new Map();
    let covered = 0, left = 0, best = -1;
    const need = new Set(required);
    for (let right = 0; right < words.length; right++) {
        const word = words[right];
        if (need.has(word)) {
            const count = (counts.get(word) || 0) + 1;
            counts.set(word, count);
            if (count === 1) covered++;
        }
        let length = right - left + 1;
        while (covered === need.size) {
            if (best === -1 || length < best) best = length;
            const out = words[left];
            if (need.has(out)) {
                const count = counts.get(out) - 1;
                counts.set(out, count);
                if (count === 0) covered--;
            }
            left++;
            length--;
        }
    }
    return best;
}
