function longestBuiltString(x, y, z) {
    // Each pair is one AA and one BB, so the smaller count sets how many there are.
    const pairs = Math.min(x, y);
    // The kind with more pieces can add one extra at an end. Equal counts leave nothing to add.
    const extra = x === y ? 0 : 1;
    // Every AB piece fits too.
    const pieces = 2 * pairs + extra + z;
    return 2 * pieces;
}
