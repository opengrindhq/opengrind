function reverseOddCounts(words, chars) {
    const result = [];
    for (const word of words) {
        let count = 0;
        for (const letter of word) {
            let found = false;
            for (let i = 0; i < chars.length; i++) {
                if (chars[i] === letter) {
                    found = true;
                    break;
                }
            }
            if (found) count++;
        }
        result.push(count % 2 === 1 ? [...word].reverse().join('') : word);
    }
    return result;
}
