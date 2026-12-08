function isNStraightHand(hand, groupSize) {
    if (hand.length % groupSize !== 0) {
        return false;
    }
    const counts = new Map();
    for (const card of hand) {
        counts.set(card, (counts.get(card) || 0) + 1);
    }
    const starts = [...counts.keys()].sort((a, b) => a - b);
    for (const start of starts) {
        const groupsHere = counts.get(start);
        if (groupsHere === 0) {
            continue;
        }
        for (let value = start; value < start + groupSize; value++) {
            const left = counts.get(value) || 0;
            if (left < groupsHere) {
                return false;
            }
            counts.set(value, left - groupsHere);
        }
    }
    return true;
}
