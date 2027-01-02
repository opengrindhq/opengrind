function extractDigits(s) {
    let text = s;
    let i = 0;
    while (i < text.length) {
        if (text[i] >= '0' && text[i] <= '9') i++;
        else text = text.slice(0, i) + text.slice(i + 1);
    }
    return text;
}
