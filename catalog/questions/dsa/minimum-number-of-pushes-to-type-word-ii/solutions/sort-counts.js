function minimumPushes(word) {
    const counts = new Array(26).fill(0);
    for (let i = 0; i < word.length; i++) {
        counts[word.charCodeAt(i) - 97]++;
    }
    counts.sort((a, b) => b - a);
    let total = 0;
    for (let rank = 0; rank < 26; rank++) {
        // Eight keys, so the first eight letters cost one press, the next eight two, and so on.
        total += counts[rank] * (Math.floor(rank / 8) + 1);
    }
    return total;
}
