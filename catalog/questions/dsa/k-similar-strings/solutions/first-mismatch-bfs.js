function kSimilarity(s1, s2) {
    const n = s1.length;
    let frontier = [s1];
    const seen = new Set([s1]);
    let steps = 0;
    while (!frontier.includes(s2)) {
        const reached = [];
        for (const cur of frontier) {
            const letters = cur.split("");
            // The leftmost wrong position must receive s2[i] from some later wrong position.
            let i = 0;
            while (letters[i] === s2[i]) i++;
            const need = s2[i];
            for (let j = i + 1; j < n; j++) {
                if (letters[j] === need && letters[j] !== s2[j]) {
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                    const nxt = letters.join("");
                    [letters[i], letters[j]] = [letters[j], letters[i]];
                    if (!seen.has(nxt)) {
                        seen.add(nxt);
                        reached.push(nxt);
                    }
                }
            }
        }
        frontier = reached;
        steps++;
    }
    return steps;
}
