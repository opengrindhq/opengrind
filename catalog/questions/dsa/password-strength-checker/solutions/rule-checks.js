const LOWER = "abcdefghijklmnopqrstuvwxyz";
const UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
const DIGITS = "0123456789";

function onlyFrom(text, kind) {
    for (let at = 0; at < text.length; at++) {
        if (!kind.includes(text[at])) return false; // one character of another kind is enough
    }
    return true;
}

function checkPasswords(passwords, commonWords) {
    const result = [];
    for (const pw of passwords) {
        const tooShort = pw.length < 6;
        const allDigits = onlyFrom(pw, DIGITS);
        const allLower = onlyFrom(pw, LOWER);
        const allUpper = onlyFrom(pw, UPPER);
        let hasWord = false;
        for (const word of commonWords) {
            const start = pw.indexOf(word); // where the word begins, or -1
            if (start >= 0) {
                hasWord = true;
                break;
            }
        }
        const weak = tooShort || allDigits || allLower || allUpper || hasWord;
        result.push(weak ? "weak" : "strong");
    }
    return result;
}
