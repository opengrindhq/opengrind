function classifyCharacterCase(ch) {
    for (let i = 0; i < 26; i++) {
        const upper = String.fromCharCode('A'.charCodeAt(0) + i);
        const lower = String.fromCharCode('a'.charCodeAt(0) + i);
        if (ch === upper) return 1;
        if (ch === lower) return 0;
    }
    return -1;
}
