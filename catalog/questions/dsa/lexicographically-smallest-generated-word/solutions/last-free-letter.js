function smallestWord(str1, str2) {
    const n = str1.length, m = str2.length;
    const size = n + m - 1;
    const word = new Array(size).fill("a");
    const fixed = new Array(size).fill(false);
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
    for (let i = 0; i < n; i++) {
        if (str1[i] === "F" && word.slice(i, i + m).join("") === str2) {
            let done = false;
            for (let p = i + m - 1; p >= i; p--) {
                if (!fixed[p]) {
                    word[p] = "b";
                    fixed[p] = true;
                    done = true;
                    break;
                }
            }
            if (!done) return "";
        }
    }
    return word.join("");
}
