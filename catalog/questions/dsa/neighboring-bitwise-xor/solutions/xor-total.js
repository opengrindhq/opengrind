/**
 * @param {number[]} derived
 * @return {boolean}
 */
function doesValidArrayExist(derived) {
    let total = 0;
    for (const bit of derived) total ^= bit;
    // Every bit of the original is used twice around the ring, so a valid derived array XORs to 0.
    return total === 0;
}
