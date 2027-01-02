function firstSharedIndex(a, b) {
    const bLetters = new Set();
    for (const letter of b) {
        bLetters.add(letter);
    }
    for (let i = 0; i < a.length; i++) {
        const ch = a[i];
        const shared = bLetters.has(ch);
        if (shared) return i;
    }
    return -1;
}
