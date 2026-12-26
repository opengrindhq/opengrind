function replaceSpaces(text) {
    const out = [];
    for (const ch of text) {
        out.push(ch === ' ' ? '@40' : ch);
    }
    return out.join('');
}
