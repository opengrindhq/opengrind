function extractDigits(s) {
    let text = s;
    let i = 0;
    while (i < text.length) {
        const ch = text[i];
        if (ch >= '0' && ch <= '9') i++;
        else text = text.slice(0, i) + text.slice(i + 1);
    }
    return text;
}
