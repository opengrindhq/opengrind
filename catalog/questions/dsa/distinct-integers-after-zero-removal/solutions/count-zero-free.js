function distinctAfterZeroRemoval(n) {
    const digits = String(n);
    const k = digits.length;
    let total = 0;
    for (let d = 1; d < k; d++) total += power9(d);
    for (let i = 0; i < k; i++) {
        const c = Number(digits[i]);
        if (c === 0) return total;
        total += (c - 1) * power9(k - i - 1);
    }
    return total + 1;
}

function power9(e) {
    let p = 1;
    for (let j = 0; j < e; j++) p *= 9;
    return p;
}
