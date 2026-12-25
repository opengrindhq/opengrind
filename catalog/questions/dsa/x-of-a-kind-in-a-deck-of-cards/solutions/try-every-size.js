/**
 * @param {number[]} deck
 * @return {boolean}
 */
function hasGroupsSizeX(deck) {
    const counts = new Map();
    for (const card of deck) {
        counts.set(card, (counts.get(card) || 0) + 1);
    }
    for (let size = 2; size <= deck.length; size++) {
        let fits = true;
        for (const count of counts.values()) {
            const left = count % size;
            if (left > 0) {
                fits = false;
                break;
            }
        }
        if (fits) {
            return true;
        }
    }
    return false;
}
