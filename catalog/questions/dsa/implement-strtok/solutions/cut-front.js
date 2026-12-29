function tokenize(text, delimiters) {
    const tokens = [];
    let rest = text;
    while (rest.length > 0) {
        let end = 0;
        while (end < rest.length && !delimiters.includes(rest[end])) {
            end++;
        }
        if (end > 0) {
            const token = rest.slice(0, end);
            tokens.push(token);
        }
        rest = rest.slice(end + 1);
    }
    return tokens;
}
