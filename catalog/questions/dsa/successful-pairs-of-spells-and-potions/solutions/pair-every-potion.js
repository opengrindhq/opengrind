function successfulPairs(spells, potions, success) {
    const counts = [];
    for (const spell of spells) {
        let total = 0;
        for (const potion of potions) {
            const product = spell * potion;
            if (product >= success) total++;
        }
        counts.push(total);
    }
    return counts;
}
