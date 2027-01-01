/**
 * @param {number[]} nums
 * @return {number}
 */
function maximumStrongPairXor(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    let best = 0;
    for (let i = 0; i < ordered.length - 1; i++) {
        const x = ordered[i];
        const limit = 2 * x;
        for (let j = i + 1; j < ordered.length; j++) {
            const y = ordered[j];
            if (y > limit) {
                break;
            }
            const value = x ^ y;
            best = Math.max(best, value);
        }
    }
    return best;
}
