function titleToNumber(columnTitle) {
    let total = 0;
    const n = columnTitle.length;
    for (let i = 0; i < n; i++) {
        const ch = columnTitle[i];
        const value = ch.charCodeAt(0) - 64; // A is 1, Z is 26
        let place = 1; // 1 for the last letter, 26 times more for each place to its left
        for (let k = 0; k < n - 1 - i; k++) {
            place *= 26;
        }
        const part = value * place;
        total += part;
    }
    return total;
}
