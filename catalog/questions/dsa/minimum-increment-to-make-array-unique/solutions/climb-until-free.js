/**
 * @param {number[]} nums
 * @return {number}
 */
function minIncrementForUnique(nums) {
    const taken = new Set();
    let moves = 0;
    for (const x of nums) {
        let slot = x;
        while (taken.has(slot)) {
            slot++;
        }
        taken.add(slot);
        const distance = slot - x;
        moves += distance;
    }
    return moves;
}
