/**
 * @param {number[]} dist
 * @param {number} hour
 * @return {number}
 */
function minSpeedOnTime(dist, hour) {
    // The hour has at most two decimals, so this is exact. Products can exceed 2^53, so use BigInt.
    const hundredths = BigInt(Math.round(hour * 100));
    const last = BigInt(dist[dist.length - 1]);
    for (let speed = 1; speed <= 10000000; speed++) {
        // Every ride but the last is rounded up: the next one leaves at a whole hour.
        let wholeHours = 0;
        for (let i = 0; i + 1 < dist.length; i++) {
            wholeHours += Math.ceil(dist[i] / speed);
        }
        // wholeHours + last / speed <= hour, multiplied through so that nothing is rounded.
        const bigSpeed = BigInt(speed);
        if (100n * (BigInt(wholeHours) * bigSpeed + last) <= hundredths * bigSpeed) return speed;
    }
    return -1;
}
