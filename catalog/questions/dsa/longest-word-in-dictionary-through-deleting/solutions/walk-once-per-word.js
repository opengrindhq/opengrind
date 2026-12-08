function findLongestWord(s, dictionary) {
    let best = "";
    for (const word of dictionary) {
        if (word.length < best.length || (word.length === best.length && word >= best)) continue;
        // Walk s once, matching the word's letters in order.
        let i = 0;
        for (const letter of s) {
            if (i < word.length && letter === word[i]) i++;
        }
        if (i === word.length) best = word;
    }
    return best;
}
