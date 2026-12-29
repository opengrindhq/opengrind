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
        const token = text.slice(i, j);
        tokens.push(token);
        i = j;
    }
    return tokens;
}
