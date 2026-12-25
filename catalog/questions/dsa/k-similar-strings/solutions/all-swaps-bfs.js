function kSimilarity(s1, s2) {
    if (s1 === s2) return 0;
    const n = s1.length;
    const swaps = new Map([[s1, 0]]); // every string reached, with the fewest swaps that make it
    const queue = [s1];
    for (let head = 0; head < queue.length; head++) {
        const cur = queue[head];
        const letters = cur.split("");
        for (let i = 0; i < n; i++) {
            for (let j = i + 1; j < n; j++) {
                if (letters[i] === letters[j]) continue;
                [letters[i], letters[j]] = [letters[j], letters[i]];
                const nxt = letters.join("");
                [letters[i], letters[j]] = [letters[j], letters[i]];
                if (nxt === s2) return swaps.get(cur) + 1;
                if (!swaps.has(nxt)) {
                    swaps.set(nxt, swaps.get(cur) + 1);
                    queue.push(nxt);
                }
            }
        }
    }
    return -1;
}
