function asciiToString(codes) {
    let text = '';
    for (let i = 0; i < codes.length; i++) {
        const code = codes[i];
        const ch = String.fromCharCode(code);
        text = text + ch;
    }
    return text;
}
