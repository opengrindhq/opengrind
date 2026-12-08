/**
 * @param {number[]} cards
 * @return {number}
 */
function minimumCardPickup(cards) {
    const lastSeen = new Map();
    let best = -1;
    for (let j = 0; j < cards.length; j++) {
        const value = cards[j];
        if (lastSeen.has(value)) {
            const run = j - lastSeen.get(value) + 1;
            if (best === -1 || run < best) best = run;
        }
        lastSeen.set(value, j);
    }
    return best;
}
