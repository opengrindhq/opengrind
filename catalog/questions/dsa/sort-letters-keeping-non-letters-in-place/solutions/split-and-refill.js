function sortLetters(s) {
    const upper = [], lower = [];
    for (const c of s) {
        if (c >= 'A' && c <= 'Z') upper.push(c);
        else if (c >= 'a' && c <= 'z') lower.push(c);
    }
    upper.sort();
    lower.sort();
    const letters = upper.concat(lower);

    const chars = s.split('');
    let k = 0;  // the next letter to write
    for (let i = 0; i < chars.length; i++) {
        if (isLetter(chars[i])) chars[i] = letters[k++];
    }
    return chars.join('');
}

function isLetter(c) {
    return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
}
