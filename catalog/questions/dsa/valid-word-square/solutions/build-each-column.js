function validWordSquare(words) {
    const n = words.length;
    for (let k = 0; k < n; k++) {
        const row = words[k];
        let column = "";
        for (const word of words) {
            if (k < word.length) column += word[k];
        }
        if (column !== row) return false;
    }
    return true;
}
