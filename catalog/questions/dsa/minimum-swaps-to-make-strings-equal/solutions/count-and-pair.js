/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumSwap(s1, s2) {
    let xOverY = 0;
    let yOverX = 0;
    for (let i = 0; i < s1.length; i++) {
        const top = s1[i];
        const bottom = s2[i];
        if (top === 'x' && bottom === 'y') {
            xOverY++;
        } else if (top === 'y' && bottom === 'x') {
            yOverX++;
        }
    }

    const total = xOverY + yOverX;
    if (total % 2 !== 0) {
        return -1;
    }
    const pairSwaps = Math.floor(xOverY / 2) + Math.floor(yOverX / 2);
    const leftoverSwaps = 2 * (xOverY % 2);
    return pairSwaps + leftoverSwaps;
}
