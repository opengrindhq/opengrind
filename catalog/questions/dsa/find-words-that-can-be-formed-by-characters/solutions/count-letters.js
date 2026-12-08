/**
 * @param {string[]} words
 * @param {string} chars
 * @return {number}
 */
function countCharacters(words, chars) {
    const available = new Array(26).fill(0);
    for (const c of chars) available[c.charCodeAt(0) - 97]++;
    let total = 0;
    for (const word of words) {
        const needed = new Array(26).fill(0);
        for (const c of word) needed[c.charCodeAt(0) - 97]++;
        let spelled = true;
        for (let k = 0; k < 26; k++) {
            if (needed[k] > available[k]) {
                spelled = false;
                break;
            }
        }
        if (spelled) total += word.length;
    }
    return total;
}
