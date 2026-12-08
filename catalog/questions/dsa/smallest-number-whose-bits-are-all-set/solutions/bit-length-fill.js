/**
 * @param {number} n
 * @return {number}
 */
function smallestNumber(n) {
    const bits = n.toString(2).length;  // how many bits n needs
    return (2 ** bits) - 1;
}
