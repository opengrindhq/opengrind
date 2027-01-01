function multiplyOverflows(a, b) {
    const low = -2147483648, top = 2147483647;
    // Exact up to 2^53. A larger product may be rounded, but it stays far outside the range.
    const product = a * b;
    return product < low || product > top;
}
