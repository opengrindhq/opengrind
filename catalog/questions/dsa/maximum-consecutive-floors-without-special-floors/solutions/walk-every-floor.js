function maxConsecutive(bottom, top, special) {
    const specialSet = new Set(special);
    let best = 0, run = 0;
    for (let floor = bottom; floor <= top; floor++) {
        if (specialSet.has(floor)) {
            run = 0;
        } else {
            run += 1;
            best = Math.max(best, run);
        }
    }
    return best;
}
