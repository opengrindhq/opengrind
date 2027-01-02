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
    const free = [];
    for (let p = 0; p < size; p++) {
        if (!fixed[p]) free.push(p);
    }
    // Fill the free letters with a's and b's, in dictionary order, until no F window spells str2.
    while (true) {
        const tried = word.join("");
        let broken = 0;
        while (broken < n && (str1[broken] === "T" || !tried.startsWith(str2, broken))) broken++;
        if (broken === n) return tried;
        let k = free.length - 1;
        while (k >= 0 && word[free[k]] === "b") {
            word[free[k]] = "a";
            k--;
        }
        if (k < 0) return "";
        word[free[k]] = "b";
    }
}
