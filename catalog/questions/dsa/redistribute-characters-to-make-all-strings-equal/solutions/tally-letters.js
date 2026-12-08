function makeEqual(words) {
    const counts = new Array(26).fill(0);
    for (const w of words) {
        for (const ch of w) counts[ch.charCodeAt(0) - 97]++;
    }
    const n = words.length;
    return counts.every((c) => c % n === 0);
}
