function minTimeToType(word) {
    let total = 0;
    let pos = 0;
    for (const ch of word) {
        const target = ch.charCodeAt(0) - 97;
        const gap = Math.abs(target - pos);
        const other = 26 - gap;
        const moves = Math.min(gap, other);
        total += moves + 1;
        pos = target;
    }
    return total;
}
