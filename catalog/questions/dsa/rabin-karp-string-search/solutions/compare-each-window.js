function findOccurrences(text, pattern) {
    const n = text.length, m = pattern.length;
    const found = [];
    for (let i = 0; i <= n - m; i++) {
        let j = 0;
        while (j < m && text[i + j] === pattern[j]) j++;
        if (j === m) found.push(i);
    }
    return found;
}
