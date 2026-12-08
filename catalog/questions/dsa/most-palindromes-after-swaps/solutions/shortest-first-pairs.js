function maxPalindromesAfterOperations(words) {
    const letters = new Array(26).fill(0);
    const lengths = [];
    for (const word of words) {
        lengths.push(word.length);
        for (const ch of word) {
            letters[ch.charCodeAt(0) - 97]++;
        }
    }
    let pairs = 0;
    for (const count of letters) {
        pairs += Math.floor(count / 2);
    }
    lengths.sort((a, b) => a - b);
    let best = 0;
    for (const length of lengths) {
        const need = Math.floor(length / 2);
        if (need > pairs) {
            break;
        }
        pairs -= need;
        best++;
    }
    return best;
}
