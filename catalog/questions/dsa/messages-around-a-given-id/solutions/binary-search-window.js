function messagesAround(ids, target) {
    let lo = 0, hi = ids.length;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (ids[mid] < target) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    const spot = lo;
    let end = spot + 5;
    if (spot < ids.length && ids[spot] === target) {
        end = spot + 6;
    }
    return ids.slice(Math.max(0, spot - 5), Math.min(end, ids.length));
}
