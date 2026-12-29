/**
 * @param {string} s
 * @return {string}
 */
function mostFrequentChar(s) {
    let best = s[0];
    let bestCount = 0;
    for (let i = 0; i < s.length; i++) {
        const letter = s[i];
        let count = 0;
        for (let j = 0; j < s.length; j++) {
            if (s[j] === letter) count++;
        }
        if (count > bestCount) { // a tie keeps the earlier character
            best = letter;
            bestCount = count;
        }
    }
    return best;
}
