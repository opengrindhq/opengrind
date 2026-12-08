function numOfStrings(patterns, word) {
    let count = 0;
    for (const p of patterns) {
        if (word.includes(p)) count++;
    }
    return count;
}
