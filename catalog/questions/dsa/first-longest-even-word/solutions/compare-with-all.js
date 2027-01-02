function firstLongestEvenWord(text) {
    // Repeated spaces leave empty pieces; drop them.
    const words = text.split(" ").filter((word) => word.length > 0);
    for (let i = 0; i < words.length; i++) {
        const n = words[i].length;
        const spare = n % 2; // 1 when one letter is left without a partner
        if (spare === 1) continue;
        let beatenBy = -1; // where a longer even word is; -1 while none is found
        for (let j = 0; j < words.length; j++) {
            const m = words[j].length;
            if (m % 2 === 0 && m > n) {
                beatenBy = j;
                break;
            }
        }
        if (beatenBy === -1) return words[i];
    }
    return "00";
}
