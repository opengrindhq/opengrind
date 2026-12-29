function minMax(a, b) {
    const diff = a - b;
    // All ones (-1) when a is smaller, zero otherwise.
    const mask = diff >> 31;
    // The whole difference when a is smaller, zero otherwise.
    const fix = diff & mask;
    const low = b + fix;
    const high = a - fix;
    return [low, high];
}
