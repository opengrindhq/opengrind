function maxAscent(days, up, down) {
    let best = 0;
    for (let ups = 0; ups <= days; ups++) {
        const total = ups * up;
        const downs = Math.floor(total / down);
        const rest = total % down; // metres still above the start
        const used = ups + downs;
        if (rest === 0 && used <= days) best = Math.max(best, total);
    }
    return best;
}
