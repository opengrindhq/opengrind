/**
 * @param {number} n
 * @return {number}
 */
function pivotInteger(n) {
    const total = n * (n + 1) / 2;
    let root = Math.floor(Math.sqrt(total));
    while (root * root > total) {
        root--;
    }
    while ((root + 1) * (root + 1) <= total) {
        root++;
    }
    return root * root === total ? root : -1;
}
