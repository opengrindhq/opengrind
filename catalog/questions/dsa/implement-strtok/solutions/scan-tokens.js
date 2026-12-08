function tokenize(text, delimiters) {
    const tokens = [];
    let i = 0;
    const n = text.length;
    while (i < n) {
        if (delimiters.includes(text[i])) {
            i++;
            continue;
        }
        let j = i;
        while (j < n && !delimiters.includes(text[j])) {
            j++;
        }
        tokens.push(text.slice(i, j));
        i = j;
    }
    return tokens;
}
