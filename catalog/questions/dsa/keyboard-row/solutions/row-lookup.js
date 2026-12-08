function findWords(words) {
    const rows = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];
    const rowOf = {};
    rows.forEach((row, index) => {
        for (const letter of row) rowOf[letter] = index;
    });
    return words.filter((word) => {
        const rowsUsed = new Set([...word.toLowerCase()].map((letter) => rowOf[letter]));
        return rowsUsed.size === 1;
    });
}
