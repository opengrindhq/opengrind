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
        const made = Math.floor(count / 2);
        pairs += made;
    }
    lengths.sort((a, b) => a - b);
    let left = pairs;
    let best = 0;
    for (const length of lengths) {
        const need = Math.floor(length / 2); // the middle letter of an odd length needs no partner
        if (need > left) {
            break; // every later word needs at least as many
        }
        left -= need;
        best++;
    }
    return best;
}
