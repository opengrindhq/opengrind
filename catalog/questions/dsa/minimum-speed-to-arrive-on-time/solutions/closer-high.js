/**
 * @param {number[]} dist
 * @param {number} hour
 * @return {number}
 */
function minSpeedOnTime(dist, hour) {
    // The hour has at most two decimals, so this is exact.
    const hundredths = Math.round(hour * 100);
    const last = dist[dist.length - 1];
    // Every ride but the last uses at least one whole hour. This is the most the last ride can have.
    const left = hundredths - 100 * (dist.length - 1);
    if (left <= 0) return -1;
    // At this speed the rides before the last take one hour each, and the last fits in what is left.
    let longest = 0;
    for (const d of dist) longest = Math.max(longest, d);
    let low = 1, high = Math.max(longest, Math.ceil((100 * last) / left));
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        // Every ride but the last is rounded up: the next one leaves at a whole hour.
        let wholeHours = 0;
        for (let i = 0; i + 1 < dist.length; i++) {
            wholeHours += Math.ceil(dist[i] / mid);
        }
        // wholeHours + last / mid <= hour, multiplied through so that nothing is rounded.
        // Products can exceed 2^53, so use BigInt.
        const bigMid = BigInt(mid);
        if (100n * (BigInt(wholeHours) * bigMid + BigInt(last)) <= BigInt(hundredths) * bigMid) {
            high = mid;  // every faster speed is on time too; mid may still be the smallest
        } else {
            low = mid + 1;  // mid is late, so every slower speed is too
        }
    }
    return low;
}
