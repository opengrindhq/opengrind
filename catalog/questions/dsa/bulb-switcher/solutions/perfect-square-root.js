/**
 * @param {number} n
 * @return {number}
 */
function bulbSwitch(n) {
    // The floating-point root can land one step off, so check both neighbours before answering.
    let root = Math.floor(Math.sqrt(n));
    while (root * root > n) {
        root--;
    }
    while ((root + 1) * (root + 1) <= n) {
        root++;
    }
    return root;
}
