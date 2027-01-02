function minAdditions(s) {
    const lengths = [];
    let i = 0;
    while (i < s.length) {
        let j = i;
        while (j < s.length && s[j] === s[i]) j++;
        lengths.push(j - i);
        i = j;
    }
    const longest = lengths.reduce((a, b) => Math.max(a, b), 0);
    let total = 0;
    for (const length of lengths) {
        const gap = longest - length;
        total += gap;
    }
    return total;
}
