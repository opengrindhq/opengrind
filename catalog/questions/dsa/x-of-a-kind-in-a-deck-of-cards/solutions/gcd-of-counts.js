/**
 * @param {number[]} deck
 * @return {boolean}
 */
function hasGroupsSizeX(deck) {
    const counts = new Map();
    for (const card of deck) {
        counts.set(card, (counts.get(card) || 0) + 1);
    }
    // Fold the counts into their greatest common divisor, the biggest size that divides them all.
    let g = 0;
    for (const count of counts.values()) {
        let a = g, b = count;
        while (b > 0) {
            const left = a % b;
            a = b;
            b = left;
        }
        g = a;
    }
    return g >= 2;
}
