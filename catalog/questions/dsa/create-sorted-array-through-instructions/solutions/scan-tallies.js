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
    const tally = new Array(size + 1).fill(0); // tally[v]: how many times v is in the container
    let cost = 0;
    for (const value of instructions) {
        let less = 0;
        for (let v = 1; v < value; v++) {
            less += tally[v];
        }
        let greater = 0;
        for (let v = value + 1; v <= size; v++) {
            greater += tally[v];
        }
        cost = (cost + Math.min(less, greater)) % MOD;
        tally[value]++;
    }
    return cost;
}
