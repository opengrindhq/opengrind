function extractDigits(s) {
    let out = '';
    for (const ch of s) {
        if (ch >= '0' && ch <= '9') out += ch;
    }
    return out;
}
