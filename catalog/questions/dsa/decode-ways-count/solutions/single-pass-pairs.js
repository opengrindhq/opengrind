function countCommandUnits(s) {
    let total = s.length;
    for (let i = 0; i + 1 < s.length; i++) {
        const pair = (s.charCodeAt(i) - 48) * 10 + (s.charCodeAt(i + 1) - 48);
        if (pair <= 26) total++;
    }
    return total;
}
