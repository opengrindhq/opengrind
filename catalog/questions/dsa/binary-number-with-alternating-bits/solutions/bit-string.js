function hasAlternatingBits(n) {
    const text = n.toString(2);  // the bits of n, highest first
    for (let i = 1; i < text.length; i++) {
        const left = text[i - 1];
        const right = text[i];
        const differs = left !== right;
        if (!differs) return false;
    }
    return true;
}
