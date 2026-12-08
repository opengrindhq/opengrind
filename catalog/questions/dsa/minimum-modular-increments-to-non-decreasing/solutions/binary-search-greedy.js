function minIncrements(modulus, values) {
    const feasible = (k) => {
        let prev = 0;
        for (const a of values) {
            if (((prev - a) % modulus + modulus) % modulus <= k) continue;
            if (a > prev) prev = a;
            else return false;
        }
        return true;
    };
    let lo = 0, hi = modulus - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (feasible(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
