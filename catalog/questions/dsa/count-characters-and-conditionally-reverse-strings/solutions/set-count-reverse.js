function reverseOddCounts(words, chars) {
    const wanted = new Set(chars);
    return words.map(word => {
        let count = 0;
        for (const letter of word) {
            const found = wanted.has(letter);
            if (found) count++;
        }
        return count % 2 === 1 ? [...word].reverse().join('') : word;
    });
}
