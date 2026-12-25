function findWords(words) {
    const rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];
    const rowOf = {};
    rows.forEach((row, number) => {
        for (const letter of row) rowOf[letter] = number;
    });

    const result = [];
    for (const word of words) {
        const lower = word.toLowerCase();
        const rowsUsed = new Set();
        for (const letter of lower) rowsUsed.add(rowOf[letter]);
        if (rowsUsed.size === 1) result.push(word);
    }
    return result;
}
