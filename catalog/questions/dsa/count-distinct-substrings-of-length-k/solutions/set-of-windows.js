function countDistinctSubstrings(password, k) {
    const seen = new Set();
    for (let i = 0; i + k <= password.length; i++) {
        seen.add(password.substring(i, i + k));
    }
    return seen.size;
}
