function maxAscent(days, up, down) {
    const g = gcd(up, down);
    const blockDays = (up + down) / g;
    const blockGain = (up * down) / g;
    return Math.floor(days / blockDays) * blockGain;
}

function gcd(a, b) {
    return b === 0 ? a : gcd(b, a % b);
}
