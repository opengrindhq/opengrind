function toDecimal(digits, base) {
    let total = 0;
    for (const ch of digits) {
        const value = ch >= 'A' ? ch.charCodeAt(0) - 55 : ch.charCodeAt(0) - 48;
        if (value >= base) return -1;
        const shifted = total * base;
        total = shifted + value;
    }
    return total;
}
