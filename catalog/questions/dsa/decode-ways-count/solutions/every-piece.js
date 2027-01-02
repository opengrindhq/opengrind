function countCommandUnits(s) {
    let total = 0;
    for (let start = 0; start < s.length; start++) {
        for (let end = start; end < s.length; end++) {
            const width = end - start + 1;
            if (width === 1) {
                total++;
            } else if (width === 2) {
                const pair = (s.charCodeAt(start) - 48) * 10 + (s.charCodeAt(end) - 48);
                if (pair <= 26) total++;
            }
        }
    }
    return total;
}
