function maxValue(n, x) {
    const digit = String(x);
    if (n[0] === '-') {
        // A negative number is largest when its size is smallest.
        for (let i = 1; i < n.length; i++) {
            if (n[i] > digit) return n.slice(0, i) + digit + n.slice(i);
        }
    } else {
        for (let i = 0; i < n.length; i++) {
            if (n[i] < digit) return n.slice(0, i) + digit + n.slice(i);
        }
    }
    return n + digit;
}
