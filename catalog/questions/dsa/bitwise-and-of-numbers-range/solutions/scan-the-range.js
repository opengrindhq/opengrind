/**
 * @param {number} left
 * @param {number} right
 * @return {number}
 */
function rangeBitwiseAnd(left, right) {
    let result = left;
    for (let value = left + 1; value <= right; value++) {
        result &= value;
    }
    return result;
}
