function toLowerCase(s) {
    let out = "";
    for (const ch of s) {
        const code = ch.charCodeAt(0);
        if (code >= 65 && code <= 90) {
            // 'a' is 32 above 'A' in character codes.
            out += String.fromCharCode(code + 32);
        } else {
            out += ch;
        }
    }
    return out;
}
