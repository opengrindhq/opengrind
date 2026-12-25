function reverseOnlyLetters(s) {
    const isLetter = c => /[A-Za-z]/.test(c);
    const letters = [...s].filter(isLetter);
    const out = [];
    for (const c of s) {
        if (isLetter(c)) {
            const taken = letters.pop();  // the last letter not used yet
            out.push(taken);
        } else {
            out.push(c);
        }
    }
    return out.join("");
}
