function toLowerCase(s) {
    let out = "";
    for (const ch of s) {
        const code = ch.charCodeAt(0);
        // 65 is the code of 'A' and 90 the code of 'Z'. Both ends count.
        if (code >= 65 && code <= 90) {
            // Every small letter's code is 32 more than its capital's.
            const small = code + 32;
            out += String.fromCharCode(small);
        } else {
            out += ch;
        }
    }
    return out;
}
