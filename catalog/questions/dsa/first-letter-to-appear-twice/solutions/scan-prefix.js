/**
 * @param {string} s
 * @return {character}
 */
function repeatedCharacter(s) {
    for (let i = 0; i < s.length; i++) {
        for (let j = 0; j < i; j++) {
            if (s[i] === s[j]) {
                return s[i];
            }
        }
    }
    return '';
}
