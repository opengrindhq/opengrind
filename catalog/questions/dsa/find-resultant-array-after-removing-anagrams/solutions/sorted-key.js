function removeAnagrams(words) {
    const result = [];
    let lastKey = null;
    for (const word of words) {
        const key = word.split("").sort().join("");
        if (key !== lastKey) {
            result.push(word);
            lastKey = key;
        }
    }
    return result;
}
