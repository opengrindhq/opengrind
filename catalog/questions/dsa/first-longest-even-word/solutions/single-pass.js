function firstLongestEvenWord(text) {
    let best = "00";
    let bestLen = 0;
    for (const word of text.split(" ")) {
        const n = word.length;
        if (n > 0 && n % 2 === 0 && n > bestLen) {
            best = word;
            bestLen = n;
        }
    }
    return best;
}
