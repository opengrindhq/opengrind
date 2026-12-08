function subStrHash(s, power, modulo, k, hashValue) {
    // BigInt keeps products of two values near 10^9 exact.
    const p = BigInt(power), m = BigInt(modulo), target = BigInt(hashValue);
    const val = (i) => BigInt(s.charCodeAt(i) - 96);
    // Weight of the last letter of a window: it is the one that leaves when the window slides left.
    let top = 1n;
    for (let t = 0; t < k - 1; t++) top = (top * p) % m;
    const start = s.length - k;
    // Hash of the last window, built from its last letter back to its first.
    let h = 0n;
    for (let t = k - 1; t >= 0; t--) h = (h * p + val(start + t)) % m;
    let answer = "";
    for (let i = start; i >= 0; i--) {
        if (h === target) answer = s.slice(i, i + k);
        if (i > 0) {
            const drop = (h - (val(i + k - 1) * top) % m + m) % m;
            h = (val(i - 1) + p * drop) % m;
        }
    }
    return answer;
}
