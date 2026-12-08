/**
 * @param {string} word
 * @return {boolean}
 */
function detectCapitalUse(word) {
    let capitals = 0;
    for (const ch of word) {
        if (ch >= 'A' && ch <= 'Z') capitals++;
    }
    if (capitals === 0 || capitals === word.length) return true;
    return capitals === 1 && word[0] >= 'A' && word[0] <= 'Z';
}
