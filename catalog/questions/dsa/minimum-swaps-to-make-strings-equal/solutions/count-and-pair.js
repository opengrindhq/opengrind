/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumSwap(s1, s2) {
    let xOverY = 0;
    let yOverX = 0;
    for (let i = 0; i < s1.length; i++) {
        if (s1[i] === 'x' && s2[i] === 'y') {
            xOverY++;
        } else if (s1[i] === 'y' && s2[i] === 'x') {
            yOverX++;
        }
    }
    if ((xOverY + yOverX) % 2 !== 0) {
        return -1;
    }
    return Math.floor(xOverY / 2) + Math.floor(yOverX / 2) + 2 * (xOverY % 2);
}
