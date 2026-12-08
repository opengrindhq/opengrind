function toDecimal(digits, base) {
    let value = 0;
    for (const ch of digits) {
        const d = ch >= 'A' ? ch.charCodeAt(0) - 55 : ch.charCodeAt(0) - 48;
        if (d >= base) return -1;
        value = value * base + d;
    }
    return value;
}
