function sortLetters(s) {
    const chars = s.split('');
    for (let i = 0; i < chars.length; i++) {
        if (isLetter(chars[i])) {
            // Find the smallest letter from here on. Uppercase letters have smaller codes.
            let smallest = i;
            for (let j = i + 1; j < chars.length; j++) {
                if (isLetter(chars[j]) && chars[j] < chars[smallest]) smallest = j;
            }
            [chars[i], chars[smallest]] = [chars[smallest], chars[i]];
        }
    }
    return chars.join('');
}

function isLetter(c) {
    return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
}
