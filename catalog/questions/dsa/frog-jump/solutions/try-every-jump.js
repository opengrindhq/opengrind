/**
 * @param {number[]} stones
 * @return {boolean}
 */
function canCross(stones) {
    const lastIndex = stones.length - 1;
    const index = new Map();
    for (let i = 0; i <= lastIndex; i++) index.set(stones[i], i);
    // Each state is [index of the stone the frog is on, length of its last jump].
    // The first stone counts as a jump of 0, so the only first jump allowed is 1.
    const stack = [[0, 0]];
    while (stack.length > 0) {
        const [i, last] = stack.pop();
        if (i === lastIndex) return true;
        const position = stones[i];
        const shorter = last - 1, longer = last + 1;
        for (let step = shorter; step <= longer; step++) {
            const landing = position + step;
            if (step > 0 && index.has(landing)) stack.push([index.get(landing), step]);
        }
    }
    return false;
}
