function firstRepeated(s) {
    for (let i = 0; i < s.length; i++) {
        const rest = s.slice(i + 1);
        if (rest.includes(s[i])) {
            return s[i];
        }
    }
    return '%';
}
