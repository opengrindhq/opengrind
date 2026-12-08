function toPascalCase(text) {
    const out = [];
    let startOfWord = true;
    for (const ch of text) {
        if (ch === ' ') {
            startOfWord = true;
        } else {
            out.push(startOfWord ? ch.toUpperCase() : ch);
            startOfWord = false;
        }
    }
    return out.join('');
}
