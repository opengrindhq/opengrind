function bitOperations(n, i) {
    const mask = 1 << i;
    const kept = n & mask;
    const withSet = n | mask;
    const cleared = n & ~mask;
    const flipped = n ^ mask;

    let count = 0;
    let current = n;
    while (current > 0) {
        count++;
        const below = current - 1;
        const rest = current & below;
        current = rest;
    }

    return [kept !== 0 ? 1 : 0, withSet, cleared, flipped, count];
}
