function convertLetters(s) {
    const parts = [];
    for (const ch of s) {
        if (ch >= '0' && ch <= '9') {
            parts.push(ch);
        } else {
            parts.push(String(ch.toUpperCase().charCodeAt(0) - 'A'.charCodeAt(0) + 1));
        }
    }
    return parts.join('');
}
