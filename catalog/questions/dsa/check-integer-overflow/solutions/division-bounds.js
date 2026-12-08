function multiplyOverflows(a, b) {
    const top = 2147483647, low = -2147483648;
    if (a === 0 || b === 0) return false;
    if (a === -1) return b === low;
    if (b === -1) return a === low;
    if (a > 0 && b > 0) return a > Math.trunc(top / b);
    if (a < 0 && b < 0) return a < Math.trunc(top / b);
    if (a > 0) return a > Math.trunc(low / b);
    return b > Math.trunc(low / a);
}
