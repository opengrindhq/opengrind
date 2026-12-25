/**
 * @param {number[]} dist
 * @param {number} hour
 * @return {number}
 */
function minSpeedOnTime(dist, hour) {
    // The hour has at most two decimals, so this is exact. Products can exceed 2^53, so use BigInt.
    const hundredths = BigInt(Math.round(hour * 100));
    const last = BigInt(dist[dist.length - 1]);

    // Every ride but the last is rounded up: the next one leaves at a whole hour.
    const onTime = (speed) => {
        let wholeHours = 0;
        for (let i = 0; i + 1 < dist.length; i++) {
            wholeHours += Math.ceil(dist[i] / speed);
        }
        const bigSpeed = BigInt(speed);
        // wholeHours + last ride / speed <= hour, multiplied through so that nothing is rounded.
        return 100n * (BigInt(wholeHours) * bigSpeed + last) <= hundredths * bigSpeed;
    };

    let low = 1, high = 10000000;
    if (!onTime(high)) return -1;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (onTime(mid)) {
            high = mid;  // every faster speed is on time too; mid may still be the smallest
        } else {
            low = mid + 1;  // mid is late, so every slower speed is too
        }
    }
    return low;
}
