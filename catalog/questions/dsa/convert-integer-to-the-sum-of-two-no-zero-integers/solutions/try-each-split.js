function getNoZeroIntegers(n) {
    const zeroFree = (digits) => !digits.includes('0');
    for (let a = 1; a < n; a++) {
        const b = n - a;
        const aDigits = String(a);
        const bDigits = String(b);
        if (zeroFree(aDigits) && zeroFree(bDigits)) return [a, b];
    }
    // Never reached: every n from 2 up has a zero-free split.
    return [0, 0];
}
