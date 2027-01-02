function smallestWord(str1, str2) {
    const n = str1.length, m = str2.length;
    const size = n + m - 1;
    const word = new Array(size).fill("a");
    const fixed = new Array(size).fill(false);
    // Every T clue fixes its whole window. Two clues that disagree make the answer impossible.
    for (let i = 0; i < n; i++) {
        if (str1[i] === "T") {
            for (let j = 0; j < m; j++) {
                const p = i + j;
                if (fixed[p] && word[p] !== str2[j]) return "";
                word[p] = str2[j];
                fixed[p] = true;
            }
        }
    }
    // An F clue fails only when its window spells str2. Break it at its last free letter, which is
    // the smallest change to the word.
    for (let i = 0; i < n; i++) {
        const window = word.slice(i, i + m).join("");
        if (str1[i] === "F" && window === str2) {
            let last = i + m - 1;
            while (last >= i && fixed[last]) last--;
            if (last < i) return "";
            word[last] = "b";
            fixed[last] = true;
        }
    }
    return word.join("");
}
