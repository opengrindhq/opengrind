function titleToNumber(columnTitle) {
    let total = 0;
    for (const ch of columnTitle) {
        total = total * 26 + (ch.charCodeAt(0) - 64);
    }
    return total;
}
