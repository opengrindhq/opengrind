function countCompleteSubstrings(word, k) {
    const n = word.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        const counts = new Array(26).fill(0);
        const ends = []; // where the complete substrings that begin at start end
        for (let end = start; end < n; end++) {
            if (end > start) {
                const gap = Math.abs(word.charCodeAt(end) - word.charCodeAt(end - 1));
                if (gap > 2) {
                    break;
                }
            }
            counts[word.charCodeAt(end) - 97]++;
            if (counts.every((v) => v === 0 || v === k)) {
                ends.push(end);
            }
        }
        total += ends.length;
    }
    return total;
}
