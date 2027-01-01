function maxValue(n, x) {
    const digit = String(x);
    const negative = n[0] === '-';
    const start = negative ? 1 : 0;
    for (let i = start; i < n.length; i++) {
        // A negative number is largest when its size is smallest, so there a bigger digit is the worse one.
        const worse = negative ? n[i] > digit : n[i] < digit;
        if (worse) {
            return n.slice(0, i) + digit + n.slice(i);
        }
    }
    return n + digit;
}
