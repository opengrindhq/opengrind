// The pieces that add up to `day` shares, or an empty list when they can't.
function handOver(pieces, day) {
    const chosen = [];
    let left = day;
    for (let i = pieces.length - 1; i >= 0; i--) {
        if (pieces[i] <= left) {
            chosen.push(pieces[i]);
            left -= pieces[i];
        }
    }
    return left === 0 ? chosen : [];
}

function minCuts(days) {
    const pieces = [];
    let used = 0;  // shares of the bar already made into pieces
    let day = 1;
    while (day <= days) {
        const held = handOver(pieces, day);
        if (held.length > 0) {
            day++;
        } else {
            const size = Math.min(day, days - used);
            pieces.push(size);
            used += size;
        }
    }
    return pieces.length - 1;
}
