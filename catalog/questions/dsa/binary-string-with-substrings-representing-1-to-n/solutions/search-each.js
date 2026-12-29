function queryString(s, n) {
    for (let value = 1; value <= n; value++) {
        const piece = value.toString(2); // the spelling, with no leading zeros
        const at = s.indexOf(piece);
        if (at < 0) return false;
    }
    return true;
}
