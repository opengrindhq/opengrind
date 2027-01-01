function multiplyOverflows(a, b) {
    const top = 2147483647, low = -2147483648;
    if (a === 0 || b === 0) return false;
    if (a === -1) return b === low;
    if (b === -1) return a === low;
    let limit, outside;
    if (a > 0 && b > 0) {
        limit = Math.trunc(top / b);
        outside = a > limit;
    } else if (a < 0 && b < 0) {
        limit = Math.trunc(top / b);
        outside = a < limit;
    } else if (a > 0) {
        limit = Math.trunc(low / b);
        outside = a > limit;
    } else {
        limit = Math.trunc(low / a);
        outside = b > limit;
    }
    return outside;
}
