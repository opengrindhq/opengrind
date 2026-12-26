/**
 * @param {number[]} derived
 * @return {boolean}
 */
function doesValidArrayExist(derived) {
    // Suppose the first bit of the original is 0. total is always the bit the walk has reached.
    let total = 0;
    for (const entry of derived) total ^= entry;
    // The closing entry leads back to the first bit, so the walk must end on 0 again.
    return total === 0;
}
