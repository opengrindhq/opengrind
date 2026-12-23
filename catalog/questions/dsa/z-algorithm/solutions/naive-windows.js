function countOccurrences(text, pattern) {
    const n = text.length, m = pattern.length;
    let count = 0;
    for (let start = 0; start + m <= n; start++) {
        let k = 0;
        while (k < m && text[start + k] === pattern[k]) k++;
        if (k === m) count++;
    }
    return count;
}
