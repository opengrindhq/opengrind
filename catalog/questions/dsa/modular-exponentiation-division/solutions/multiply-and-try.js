function powerThenDivide(a, b, c, m) {
    if (m === 1) return 0;
    // BigInt keeps products near 10^18 exact.
    const A = BigInt(a), C = BigInt(c), M = BigInt(m);
    let power = 1n;
    for (let used = 0; used < b; used++) {
        const product = power * A;
        power = product % M;
    }
    // Look for the number that turns C into 1, counting only what is left over after whole Ms.
    let inverse = 0n, leftOver = 0n;
    while (leftOver !== 1n) {
        inverse++;
        const multiple = C * inverse;
        leftOver = multiple % M;
    }
    const undone = power * inverse;
    const answer = undone % M;
    return Number(answer);
}
