function minHealth(damage, armor) {
    let total = 0, biggest = 0;
    for (const d of damage) {
        total += d;
        biggest = Math.max(biggest, d);
    }
    return total - Math.min(armor, biggest) + 1;
}
