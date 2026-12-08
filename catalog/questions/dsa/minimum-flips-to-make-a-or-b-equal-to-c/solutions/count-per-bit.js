/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function minFlips(a, b, c) {
    let flips = 0;
    for (let i = 0; i < 30; i++) {
        const x = Math.floor(a / 2 ** i) % 2;
        const y = Math.floor(b / 2 ** i) % 2;
        const z = Math.floor(c / 2 ** i) % 2;
        if (z === 1) {
            // One flip is enough when either number needs a 1 here and neither has one.
            if (x === 0 && y === 0) flips++;
        } else {
            // Both numbers must hold a 0 here, so every 1 among them is flipped.
            flips += x + y;
        }
    }
    return flips;
}
