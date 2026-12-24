/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function minFlips(a, b, c) {
    const width = Math.max(a, b, c).toString(2).length;
    // Zeros in front give all three texts the same length, so their columns line up.
    const aDigits = a.toString(2).padStart(width, "0");
    const bDigits = b.toString(2).padStart(width, "0");
    const cDigits = c.toString(2).padStart(width, "0");

    let flips = 0;
    for (let i = 0; i < width; i++) {
        const x = Number(aDigits[i]);
        const y = Number(bDigits[i]);
        const z = Number(cDigits[i]);
        const ones = x + y;
        let cost = 0; // A 1 is already there.
        if (z === 0) {
            cost = ones; // Both digits must end as 0, so every 1 is flipped.
        } else if (ones === 0) {
            cost = 1; // A 1 is needed and neither digit is one.
        }
        flips += cost;
    }
    return flips;
}
