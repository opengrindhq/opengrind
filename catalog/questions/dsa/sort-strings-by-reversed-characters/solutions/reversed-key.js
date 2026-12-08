function sortByReversedCharacters(strings) {
    const reversed = (s) => s.split('').reverse().join('');
    return strings.slice().sort((a, b) => {
        const ra = reversed(a), rb = reversed(b);
        return ra < rb ? -1 : ra > rb ? 1 : 0;
    });
}
