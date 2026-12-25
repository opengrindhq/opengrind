/**
 * @param {number} n
 * @return {number}
 */
function pivotInteger(n) {
    const grandTotal = n * (n + 1) / 2;
    let root = Math.floor(Math.sqrt(grandTotal));
    while (root * root > grandTotal) {
        root--;
    }
    while ((root + 1) * (root + 1) <= grandTotal) {
        root++;
    }
    return root * root === grandTotal ? root : -1;
}
