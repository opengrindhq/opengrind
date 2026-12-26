/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximizeSum(nums, k) {
    const values = [...nums];
    let score = 0;
    for (let round = 0; round < k; round++) {
        // Find where the largest number in the list is now.
        let best = 0;
        for (let i = 1; i < values.length; i++) {
            if (values[i] > values[best]) {
                best = i;
            }
        }
        const pick = values[best];
        score += pick;
        values[best] = pick + 1;
    }
    return score;
}
