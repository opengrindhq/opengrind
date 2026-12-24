/**
 * @param {string} version1
 * @param {string} version2
 * @return {number}
 */
function compareVersion(version1, version2) {
    const a = version1.split(".").map(Number);
    const b = version2.split(".").map(Number);
    const size = Math.max(a.length, b.length);
    while (a.length < size) a.push(0);
    while (b.length < size) b.push(0);
    for (let k = 0; k < size; k++) {
        const x = a[k], y = b[k];
        if (x !== y) {
            return x < y ? -1 : 1;
        }
    }
    return 0;
}
