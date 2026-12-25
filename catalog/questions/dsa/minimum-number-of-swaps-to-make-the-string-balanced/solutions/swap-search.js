/**
 * @param {string} s
 * @return {number}
 */
function minSwaps(s) {
    // Breadth-first search over every string that swaps can reach. The first balanced one found is the fewest swaps.
    const balanced = (t) => {
        let depth = 0;
        for (const c of t) {
            depth += c === "[" ? 1 : -1;
            if (depth < 0) return false;
        }
        return depth === 0;
    };

    const seen = new Set([s]);
    const queue = [[s, 0]];
    for (let head = 0; head < queue.length; head++) {
        const [t, swaps] = queue[head];
        if (balanced(t)) return swaps;
        for (let i = 0; i < t.length; i++) {
            for (let j = i + 1; j < t.length; j++) {
                if (t[i] !== t[j]) {
                    const chars = [...t];
                    [chars[i], chars[j]] = [chars[j], chars[i]];
                    const u = chars.join("");
                    if (!seen.has(u)) {
                        seen.add(u);
                        queue.push([u, swaps + 1]);
                    }
                }
            }
        }
    }
    return -1;
}
