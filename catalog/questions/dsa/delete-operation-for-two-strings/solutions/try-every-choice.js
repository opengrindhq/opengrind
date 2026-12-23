function minDistance(word1, word2) {
    // The fewest steps that make word1 from letter i on and word2 from letter j on equal.
    function go(i, j) {
        let move, fewest;
        if (i === word1.length) {
            fewest = word2.length - j; // delete every letter left in word2
        } else if (j === word2.length) {
            fewest = word1.length - i; // delete every letter left in word1
        } else if (word1[i] === word2[j]) {
            move = "keep";
            fewest = go(i + 1, j + 1);
        } else {
            move = "word1";
            const drop1 = go(i + 1, j);
            move = "word2";
            const drop2 = go(i, j + 1);
            fewest = 1 + Math.min(drop1, drop2);
        }
        return fewest;
    }

    const answer = go(0, 0);
    return answer;
}
