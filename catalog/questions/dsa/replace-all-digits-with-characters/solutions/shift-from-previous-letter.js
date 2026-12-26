function replaceDigits(s) {
    const chars = s.split("");
    for (let i = 1; i < chars.length; i += 2) {
        // Letters are never written over, so the letter before a digit is always the one from s.
        const letter = chars[i - 1];
        const shift = Number(chars[i]);
        const moved = String.fromCharCode(letter.charCodeAt(0) + shift);
        chars[i] = moved;
    }
    return chars.join("");
}
