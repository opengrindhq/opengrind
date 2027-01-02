function largestEvenAfterSwap(s) {
    const n = s.length;
    const last = Number(s[n - 1]);
    let target = -1;
    // The last digit lands at target, so the earliest position it raises gives the largest number.
    for (let i = 0; i < n - 1 && target < 0; i++) {
        const digit = Number(s[i]);
        if (digit % 2 === 0 && digit < last) target = i;
    }
    // No position can be raised. Lower the rightmost one, which costs the least.
    for (let i = n - 2; target < 0 && i >= 0; i--) {
        const digit = Number(s[i]);
        if (digit % 2 === 0) target = i;
    }
    if (target < 0) return "-1";
    const chars = s.split("");
    [chars[target], chars[n - 1]] = [chars[n - 1], chars[target]];
    return chars.join("");
}
