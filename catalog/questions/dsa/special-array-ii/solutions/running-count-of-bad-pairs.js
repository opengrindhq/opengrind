/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function isArraySpecial(nums, queries) {
    // badSoFar[i] counts the neighbouring pairs, ending at index i or before it, whose two numbers share a parity.
    const badSoFar = new Array(nums.length).fill(0);
    for (let i = 1; i < nums.length; i++) {
        const prev = nums[i - 1];
        const cur = nums[i];
        const sameParity = (cur - prev) % 2 === 0;
        const adds = sameParity ? 1 : 0;
        badSoFar[i] = badSoFar[i - 1] + adds;
    }
    const answers = [];
    for (const [left, right] of queries) {
        // The pair ending at left starts outside the range, so taking away the count at left is right.
        const upToRight = badSoFar[right];
        const upToLeft = badSoFar[left];
        const badInside = upToRight - upToLeft;
        answers.push(badInside === 0);
    }
    return answers;
}
