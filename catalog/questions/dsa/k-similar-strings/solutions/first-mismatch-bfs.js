function kSimilarity(s1, s2) {
    const n = s1.length;
    const seen = new Set([s1]);
    let frontier = new Set([s1]);
    let steps = 0;
    while (!frontier.has(s2)) {
        const next = new Set();
        for (const cur of frontier) {
            const letters = cur.split("");
            // The leftmost wrong position must receive s2[i] from some later wrong position.
            let i = 0;
            while (letters[i] === s2[i]) i++;
            for (let j = i + 1; j < n; j++) {
                if (letters[j] === s2[i] && letters[j] !== s2[j]) {
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                    const cand = letters.join("");
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                    if (!seen.has(cand)) {
                        seen.add(cand);
                        next.add(cand);
                    }
                }
            }
        }
        frontier = next;
        steps++;
    }
    return steps;
}
