function replaceSpaces(text) {
    const pieces = [];
    for (const ch of text) {
        pieces.push(ch === ' ' ? '@40' : ch);
    }
    return pieces.join('');
}
