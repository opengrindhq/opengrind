function minFatigueToSetTime(startAt, moveCost, pushCost, targetSeconds) {
    let best = -1;
    for (let minutes = 0; minutes < 100; minutes++) {
        const seconds = targetSeconds - 60 * minutes;
        if (seconds < 0 || seconds > 99) continue;
        const digits = [Math.floor(minutes / 10), minutes % 10, Math.floor(seconds / 10), seconds % 10];
        // Leading zeros only add presses, so the press list starts at its first non-zero digit.
        let first = 0;
        while (first < 3 && digits[first] === 0) first++;
        let finger = startAt;
        let cost = 0;
        for (let i = first; i < 4; i++) {
            const key = digits[i];
            const move = key === finger ? 0 : moveCost;
            const spent = move + pushCost;
            cost += spent;
            finger = key;
        }
        if (best < 0 || cost < best) best = cost;
    }
    return best;
}
