/**
 * @param {number[]} dist
 * @param {number} hour
 * @return {number}
 */
function minSpeedOnTime(dist, hour) {
    // The hour has at most two decimals, so this is exact. Products can exceed 2^53, so use BigInt.
    const hundredths = BigInt(Math.round(hour * 100));
    const last = BigInt(dist[dist.length - 1]);

    // Every ride but the last ends on a whole hour before the next one leaves.
    const onTime = (speed) => {
        let wholeHours = 0;
        for (let i = 0; i + 1 < dist.length; i++) {
            wholeHours += Math.ceil(dist[i] / speed);
        }
        const bigSpeed = BigInt(speed);
        return 100n * (BigInt(wholeHours) * bigSpeed + last) <= hundredths * bigSpeed;
    };

    let low = 1, high = 10000000;
    if (!onTime(high)) return -1;
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (onTime(mid)) {
            high = mid;
        } else {
            low = mid + 1;
        }
    }
    return low;
}
