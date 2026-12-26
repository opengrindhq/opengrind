/**
 * @param {string} s
 * @return {number[]}
 */
function countVowelsConsonantsSpaces(s) {
    let vowels = 0, consonants = 0, spaces = 0;
    for (const ch of s) {
        const lowered = ch.toLowerCase();
        if (ch === " ") {
            spaces++;
        } else if ("aeiou".includes(lowered)) {
            vowels++;
        } else {
            consonants++;
        }
    }
    return [vowels, consonants, spaces];
}
