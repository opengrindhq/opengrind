/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {boolean[]}
 */
function isArraySpecial(nums, queries) {
    // badSoFar[i] counts the neighbouring pairs, up to index i, whose two numbers share a parity.
    const badSoFar = new Array(nums.length).fill(0);
    for (let i = 1; i < nums.length; i++) {
        const sameParity = (nums[i] - nums[i - 1]) % 2 === 0;
        badSoFar[i] = badSoFar[i - 1] + (sameParity ? 1 : 0);
    }
    return queries.map(([from, to]) => badSoFar[to] === badSoFar[from]);
}
