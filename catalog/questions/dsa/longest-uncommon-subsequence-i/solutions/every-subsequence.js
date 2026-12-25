function fits(made, other) {
    let k = 0;
    for (const c of other) {
        if (k < made.length && made[k] === c) k++;
    }
    return k === made.length;
}

function findLUSlength(a, b) {
    let best = -1;
    for (const [word, other] of [[a, b], [b, a]]) {
        // Bit i of mask says whether letter i of word is kept.
        for (let mask = 1; mask < 2 ** word.length; mask++) {
            let made = "";
            for (let i = 0; i < word.length; i++) {
                if ((mask >> i) & 1) made += word[i];
            }
            const size = made.length;
            const shared = fits(made, other);
            if (!shared) best = Math.max(best, size);
        }
    }
    return best;
}
