/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @param {number} x
 * @return {number[]}
 */
function occurrencesOfElement(nums, queries, x) {
    const positions = [];
    nums.forEach((value, i) => {
        if (value === x) positions.push(i);
    });
    return queries.map((q) => (q <= positions.length ? positions[q - 1] : -1));
}
