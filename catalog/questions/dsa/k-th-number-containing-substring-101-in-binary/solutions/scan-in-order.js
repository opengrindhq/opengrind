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

// Bits i, i+1, i+2 read 1, 0, 1 when the low three bits of x >> i equal 5.
function containsPattern(x) {
    for (let i = 0; (x >> i) > 0; i++) {
        if (((x >> i) & 7) === 5) return true;
    }
    return false;
}
