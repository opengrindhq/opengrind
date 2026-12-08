function minTimeToType(word) {
    let total = 0;
    let pos = 0;
    for (const ch of word) {
        const target = ch.charCodeAt(0) - 97;
        const gap = Math.abs(target - pos);
        total += Math.min(gap, 26 - gap) + 1;
        pos = target;
    }
    return total;
}
