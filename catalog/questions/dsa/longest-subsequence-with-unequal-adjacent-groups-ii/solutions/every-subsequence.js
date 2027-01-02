function getWordsInLongestSubsequence(words, groups) {
    const n = words.length;
    let longest = [];
    // Each bit of mask says whether that word is picked.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const picked = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                picked.push(i);
            }
        }
        let valid = true;
        for (let k = 1; k < picked.length; k++) {
            const a = picked[k - 1], b = picked[k];
            if (groups[a] === groups[b] || !oneLetterApart(words[a], words[b])) {
                valid = false;
                break;
            }
        }
        if (valid && picked.length > longest.length) {
            longest = picked;
        }
    }
    return longest.map((i) => words[i]);
}

function oneLetterApart(a, b) {
    if (a.length !== b.length) return false;
    let diff = 0;
    for (let k = 0; k < a.length; k++) {
        if (a[k] !== b[k]) {
            diff++;
            if (diff > 1) return false;
        }
    }
    return diff === 1;
}
