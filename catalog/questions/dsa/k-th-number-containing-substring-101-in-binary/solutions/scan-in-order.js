function kthSpecial(l, r, k) {
    let found = 0;
    for (let x = l; x <= r; x++) {
        if (containsPattern(x)) {
            found++;
            if (found === k) return x;
        }
    }
    return -1;
}

// The three digits starting at place i spell 101 when the low three bits of x >> i equal 5.
function containsPattern(x) {
    for (let i = 0; (x >> i) > 0; i++) {
        const window = (x >> i) & 7;
        if (window === 5) return true;
    }
    return false;
}
