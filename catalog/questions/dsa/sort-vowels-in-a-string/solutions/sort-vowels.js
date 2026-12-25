/**
 * @param {string} s
 * @return {string}
 */
function sortVowels(s) {
    const vowels = "AEIOUaeiou";
    const slots = []; // the positions that hold a vowel
    const found = []; // the vowel at each of those positions
    for (let i = 0; i < s.length; i++) {
        if (vowels.includes(s[i])) {
            slots.push(i);
            found.push(s[i]);
        }
    }
    const values = [...found].sort(); // by character code, so uppercase comes first
    const chars = [...s];
    for (let k = 0; k < slots.length; k++) {
        chars[slots[k]] = values[k];
    }
    return chars.join("");
}
