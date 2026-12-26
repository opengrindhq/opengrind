function sumMaxMin(arr) {
    const s = [...arr].sort((a, b) => a - b);
    return s[0] + s[s.length - 1];
}
