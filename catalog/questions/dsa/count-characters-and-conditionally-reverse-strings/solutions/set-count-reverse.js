function reverseOddCounts(words, chars) {
    const wanted = new Set(chars);
    return words.map(word => {
        let count = 0;
        for (const letter of word) {
            if (wanted.has(letter)) count++;
        }
        return count % 2 === 1 ? [...word].reverse().join('') : word;
    });
}
