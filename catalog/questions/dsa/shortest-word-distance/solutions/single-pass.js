function shortestDistance(words, word1, word2) {
    let last1 = -1, last2 = -1;
    let best = words.length;
    for (let i = 0; i < words.length; i++) {
        if (words[i] === word1) last1 = i;
        else if (words[i] === word2) last2 = i;
        if (last1 >= 0 && last2 >= 0) {
            const gap = Math.abs(last1 - last2);
            best = Math.min(best, gap);
        }
    }
    return best;
}
