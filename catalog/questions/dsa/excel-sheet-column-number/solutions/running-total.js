function titleToNumber(columnTitle) {
    let total = 0;
    for (let i = 0; i < columnTitle.length; i++) {
        const ch = columnTitle[i];
        const value = ch.charCodeAt(0) - 64; // A is 1, Z is 26
        const before = total * 26; // the columns in the full rows of 26 above this one
        total = before + value;
    }
    return total;
}
