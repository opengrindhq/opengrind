/**
 * @param {string} s1
 * @param {string} s2
 * @return {boolean}
 */
function checkIfCanBreak(s1, s2) {
    const a = s1.split('').sort();
    const b = s2.split('').sort();
    let firstBreaks = true, secondBreaks = true;
    for (let i = 0; i < a.length; i++) {
        if (a[i] < b[i]) firstBreaks = false;
        if (b[i] < a[i]) secondBreaks = false;
    }
    return firstBreaks || secondBreaks;
}
