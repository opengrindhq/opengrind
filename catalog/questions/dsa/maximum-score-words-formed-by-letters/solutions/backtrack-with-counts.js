/**
 * @param {string[]} words
 * @param {string[]} letters
 * @param {number[]} score
 * @return {number}
 */
function maxScoreWords(words, letters, score) {
    const available = new Array(26).fill(0);
    for (const ch of letters) {
        available[ch.charCodeAt(0) - 97]++;
    }
    let best = 0;
    const walk = (start, total) => {
        best = Math.max(best, total);
        for (let j = start; j < words.length; j++) {
            const used = [];
            let fits = true;
            let gained = 0;
            for (const ch of words[j]) {
                const k = ch.charCodeAt(0) - 97;
                available[k]--;
                used.push(k);
                gained += score[k];
                if (available[k] < 0) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                walk(j + 1, total + gained);
            }
            for (const k of used) {
                available[k]++;
            }
        }
    };
    walk(0, 0);
    return best;
}
