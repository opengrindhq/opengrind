/**
 * @param {number[]} cards
 * @return {number}
 */
function minimumCardPickup(cards) {
    const lastAt = new Map();
    let best = -1;
    for (let j = 0; j < cards.length; j++) {
        const value = cards[j];
        const last = lastAt.get(value);  // the nearest earlier card with this value, if any
        if (last !== undefined) {
            const length = j - last + 1;
            if (best === -1 || length < best) best = length;
        }
        lastAt.set(value, j);
    }
    return best;
}
