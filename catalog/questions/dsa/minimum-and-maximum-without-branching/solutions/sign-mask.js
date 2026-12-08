function minMax(a, b) {
    const diff = a - b;
    // All ones when a is smaller, zero otherwise.
    const mask = diff >> 31;
    return [b + (diff & mask), a - (diff & mask)];
}
