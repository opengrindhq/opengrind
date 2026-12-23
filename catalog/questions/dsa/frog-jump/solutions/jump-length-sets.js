/**
 * @param {number[]} stones
 * @return {boolean}
 */
function canCross(stones) {
    const n = stones.length;
    const index = new Map();
    for (let i = 0; i < n; i++) index.set(stones[i], i);
    // reach[i] holds the lengths of the last jump with which the frog can land on stone i.
    // The first stone counts as a jump of 0, so the only first jump allowed is 1.
    const reach = Array.from({length: n}, () => new Set());
    reach[0].add(0);
    for (let i = 0; i < n; i++) {
        const position = stones[i];
        for (const last of reach[i]) {
            const shorter = last - 1, longer = last + 1;
            for (let step = shorter; step <= longer; step++) {
                const landing = position + step;
                if (step <= 0) continue;
                const j = index.get(landing);
                if (j !== undefined) reach[j].add(step);
            }
        }
    }
    return reach[n - 1].size > 0;
}
