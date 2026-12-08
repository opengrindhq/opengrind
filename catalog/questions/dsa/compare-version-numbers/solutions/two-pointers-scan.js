/**
 * @param {string} version1
 * @param {string} version2
 * @return {number}
 */
function compareVersion(version1, version2) {
    let i = 0, j = 0;
    while (i < version1.length || j < version2.length) {
        // Read each revision as a number, then step past the dot after it.
        let a = 0;
        while (i < version1.length && version1[i] !== ".") {
            a = a * 10 + Number(version1[i]);
            i++;
        }
        i++;
        let b = 0;
        while (j < version2.length && version2[j] !== ".") {
            b = b * 10 + Number(version2[j]);
            j++;
        }
        j++;
        if (a !== b) {
            return a < b ? -1 : 1;
        }
    }
    return 0;
}
