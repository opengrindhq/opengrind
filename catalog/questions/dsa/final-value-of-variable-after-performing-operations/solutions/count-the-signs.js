/**
 * @param {string[]} operations
 * @return {number}
 */
function finalValueAfterOperations(operations) {
    let x = 0;
    for (const op of operations) {
        x += op.includes("+") ? 1 : -1;
    }
    return x;
}
