function countDistinctSubstrings(password, k) {
    const seen = new Set();
    for (let i = 0; i + k <= password.length; i++) {
        const end = i + k;
        const piece = password.substring(i, end);
        seen.add(piece);
    }
    return seen.size;
}
