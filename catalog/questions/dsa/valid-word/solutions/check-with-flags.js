/**
 * @param {string} word
 * @return {boolean}
 */
function isValid(word) {
    if (word.length < 3) {
        return false;
    }
    let hasVowel = false;
    let hasConsonant = false;
    for (const ch of word) {
        const c = ch.toLowerCase();
        if (c >= "0" && c <= "9") {
            continue;
        }
        if (c < "a" || c > "z") {
            return false;
        }
        if ("aeiou".includes(c)) {
            hasVowel = true;
        } else {
            hasConsonant = true;
        }
    }
    return hasVowel && hasConsonant;
}
