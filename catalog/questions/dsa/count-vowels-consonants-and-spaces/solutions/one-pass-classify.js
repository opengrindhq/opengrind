/**
 * @param {string} s
 * @return {number[]}
 */
function countVowelsConsonantsSpaces(s) {
    let vowels = 0, consonants = 0, spaces = 0;
    for (const ch of s) {
        if (ch === " ") {
            spaces++;
        } else if ("aeiou".includes(ch.toLowerCase())) {
            vowels++;
        } else {
            consonants++;
        }
    }
    return [vowels, consonants, spaces];
}
