function countDivisibleByFive(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let rest = 0;
        for (let end = start; end < n; end++) {
            const digit = Number(s[end]);
            const value = rest * 10 + digit; // same remainder as the whole substring
            rest = value % 5;
            if (rest === 0) total += 1;
        }
    }
    return total;
}
