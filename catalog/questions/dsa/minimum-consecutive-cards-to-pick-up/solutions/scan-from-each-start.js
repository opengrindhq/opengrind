/**
 * @param {number[]} cards
 * @return {number}
 */
function minimumCardPickup(cards) {
    let best = -1;
    const n = cards.length;
    for (let i = 0; i < n; i++) {
        // From each starting card, extend the run until it holds a matching pair.
        const seen = new Set();
        for (let j = i; j < n; j++) {
            if (seen.has(cards[j])) {
                const length = j - i + 1;
                if (best === -1 || length < best) best = length;
                break;
            }
            seen.add(cards[j]);
        }
    }
    return best;
}
