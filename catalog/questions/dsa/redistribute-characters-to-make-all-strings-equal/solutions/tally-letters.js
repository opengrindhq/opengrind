function makeEqual(words) {
    const n = words.length;
    const counts = new Array(26).fill(0);
    for (const word of words) {
        for (const letter of word) counts[letter.charCodeAt(0) - 97]++;
    }
    for (const count of counts) {
        const leftOver = count % n; // copies left over after giving every word the same number
        if (leftOver !== 0) return false;
    }
    return true;
}
