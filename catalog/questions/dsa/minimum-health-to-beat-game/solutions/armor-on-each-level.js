function minHealth(damage, armor) {
    const sum = (hits) => hits.reduce((total, hit) => total + hit, 0);
    let best = sum(damage) + 1; // the start needed with no armor
    for (let spot = 0; spot < damage.length; spot++) {
        const hit = damage[spot];
        const saved = Math.min(armor, hit);
        const taken = damage.slice();
        taken[spot] = hit - saved;
        const lost = sum(taken);
        const needed = lost + 1;
        best = Math.min(best, needed);
    }
    return best;
}
