/**
 * @param {number[]} instructions
 * @return {number}
 */
function createSortedArray(instructions) {
    const MOD = 1000000007;
    let size = 0;
    for (const v of instructions) {
        size = Math.max(size, v);
    }
    const tree = new Array(size + 1).fill(0);
    let cost = 0;
    for (let seen = 0; seen < instructions.length; seen++) {
        const value = instructions[seen];
        let less = 0;
        for (let i = value - 1; i > 0; i -= i & -i) {
            less += tree[i];
        }
        let atMost = 0;
        for (let i = value; i > 0; i -= i & -i) {
            atMost += tree[i];
        }
        const greater = seen - atMost;
        cost = (cost + Math.min(less, greater)) % MOD;
        for (let i = value; i <= size; i += i & -i) {
            tree[i]++;
        }
    }
    return cost;
}
