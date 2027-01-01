function asciiToString(codes) {
    const pieces = [];
    for (let i = 0; i < codes.length; i++) {
        const code = codes[i];
        const ch = String.fromCharCode(code);
        pieces.push(ch);
    }
    return pieces.join('');
}
