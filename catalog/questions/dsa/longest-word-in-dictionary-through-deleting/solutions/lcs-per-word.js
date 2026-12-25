function findLongestWord(s, dictionary) {
    let best = "";
    for (const word of dictionary) {
        // A table of common subsequence lengths between s and the word.
        let prev = new Array(word.length + 1).fill(0);
        for (const letter of s) {
            const cur = [0];
            for (let j = 1; j <= word.length; j++) {
                const target = word[j - 1];
                if (letter === target) {
                    cur.push(prev[j - 1] + 1);
                } else {
                    cur.push(Math.max(prev[j], cur[j - 1]));
                }
            }
            prev = cur;
        }
        const made = prev[word.length] === word.length;
        if (made && (word.length > best.length || (word.length === best.length && word < best))) best = word;
    }
    return best;
}
