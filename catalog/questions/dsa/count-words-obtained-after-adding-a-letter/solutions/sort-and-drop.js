function wordCount(startWords, targetWords) {
    const starts = new Set();
    for (const word of startWords) {
        starts.add([...word].sort().join(""));
    }
    let count = 0;
    for (const word of targetWords) {
        for (let i = 0; i < word.length; i++) {
            const left = word.slice(0, i) + word.slice(i + 1);
            const rest = [...left].sort().join("");
            if (starts.has(rest)) {
                count++;
                break;
            }
        }
    }
    return count;
}
