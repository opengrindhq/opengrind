function subStrHash(s, power, modulo, k, hashValue) {
    // BigInt keeps products of two values near 10^9 exact.
    const p = BigInt(power), m = BigInt(modulo), target = BigInt(hashValue);
    for (let start = 0; start + k <= s.length; start++) {
        let h = 0n, weight = 1n;
        for (let t = 0; t < k; t++) {
            if (t > 0) weight = (weight * p) % m;  // each letter weighs power times the one before it
            const at = start + t;
            const value = BigInt(s.charCodeAt(at) - 96);
            const share = (value * weight) % m;
            h = (h + share) % m;
        }
        if (h === target) return s.slice(start, start + k);
    }
    return "";
}
