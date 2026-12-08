function swapPairs(s) {
    const chars = s.split('');
    for (let i = 0; i + 1 < chars.length; i += 2) {
        [chars[i], chars[i + 1]] = [chars[i + 1], chars[i]];
    }
    return chars.join('');
}
