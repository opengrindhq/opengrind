function validWordSquare(words) {
    const n = words.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < words[i].length; j++) {
            const letter = words[i][j];
            // The partner is letter i of word j. That word may be missing, or too short.
            if (j >= n || i >= words[j].length) return false;
            const partner = words[j][i];
            if (partner !== letter) return false;
        }
    }
    return true;
}
