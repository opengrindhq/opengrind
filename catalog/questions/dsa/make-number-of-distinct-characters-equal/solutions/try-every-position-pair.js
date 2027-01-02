function isItPossible(word1, word2) {
    for (let i = 0; i < word1.length; i++) {
        for (let j = 0; j < word2.length; j++) {
            const swapped1 = word1.slice(0, i) + word2[j] + word1.slice(i + 1);
            const swapped2 = word2.slice(0, j) + word1[i] + word2.slice(j + 1);
            const new1 = new Set(swapped1).size;
            const new2 = new Set(swapped2).size;
            if (new1 === new2) return true;
        }
    }
    return false;
}
