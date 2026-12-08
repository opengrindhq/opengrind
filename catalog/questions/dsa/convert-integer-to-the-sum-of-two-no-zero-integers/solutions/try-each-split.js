function getNoZeroIntegers(n) {
    const zeroFree = (x) => !String(x).includes('0');
    for (let a = 1; a < n; a++) {
        const b = n - a;
        if (zeroFree(a) && zeroFree(b)) return [a, b];
    }
    // Unreachable for the constraints: every n in range has a zero-free split.
    return [0, 0];
}
