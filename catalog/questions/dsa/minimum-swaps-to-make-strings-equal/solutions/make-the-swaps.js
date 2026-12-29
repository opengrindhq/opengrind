/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumSwap(s1, s2) {
    const top = s1.split('');
    const bottom = s2.split('');
    const xOverY = [];
    const yOverX = [];
    for (let i = 0; i < top.length; i++) {
        if (top[i] === 'x' && bottom[i] === 'y') {
            xOverY.push(i);
        } else if (top[i] === 'y' && bottom[i] === 'x') {
            yOverX.push(i);
        }
    }
    if ((xOverY.length + yOverX.length) % 2 !== 0) {
        return -1;
    }

    let swaps = 0;
    for (const kind of [xOverY, yOverX]) {
        for (let k = 1; k < kind.length; k += 2) {
            const first = kind[k - 1];
            const second = kind[k];
            [top[first], bottom[second]] = [bottom[second], top[first]];
            swaps++;
        }
    }

    if (xOverY.length % 2 !== 0) {
        const first = xOverY[xOverY.length - 1];
        const second = yOverX[yOverX.length - 1];
        [top[first], bottom[first]] = [bottom[first], top[first]];
        swaps++;
        [top[first], bottom[second]] = [bottom[second], top[first]];
        swaps++;
    }
    return swaps;
}
