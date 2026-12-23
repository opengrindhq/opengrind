/**
 * @param {number[]} nums
 * @return {number}
 */
function countOperationsToEmptyArray(nums) {
    const queue = [...nums];
    const values = [...nums].sort((a, b) => a - b);
    let operations = 0;
    for (const smallest of values) {
        let rotations = 0;
        while (queue[0] !== smallest) {
            queue.push(queue.shift());
            rotations++;
        }
        queue.shift();
        operations += rotations + 1;
    }
    return operations;
}
