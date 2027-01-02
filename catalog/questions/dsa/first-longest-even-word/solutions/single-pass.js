function firstLongestEvenWord(text) {
    // Repeated spaces leave empty pieces; drop them.
    const words = text.split(" ").filter((word) => word.length > 0);
    let bestAt = -1; // where the kept word is; -1 while there is none
    let bestLen = 0;
    for (let i = 0; i < words.length; i++) {
        const n = words[i].length;
        const spare = n % 2; // 1 when one letter is left without a partner
        if (spare === 0 && n > bestLen) {
            bestAt = i;
            bestLen = n;
        }
    }
    return bestAt === -1 ? "00" : words[bestAt];
}
