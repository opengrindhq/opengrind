function maxUsablePens(n, r, k, c) {
    // BigInt keeps n * k exact beyond 2^53.
    const total = BigInt(r) + BigInt(n) * BigInt(k);
    const refills = total / (BigInt(c) + BigInt(k));
    const cap = BigInt(n);
    return Number(refills < cap ? refills : cap);
}
