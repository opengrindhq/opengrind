/**
 * @param {string[]} words
 * @param {string} chars
 * @return {number}
 */
function countCharacters(words, chars) {
    let total = 0;
    for (const word of words) {
        const pool = [...chars]; // every word starts with all the letters again
        let spelled = true;
        for (const letter of word) {
            const place = pool.indexOf(letter);
            if (place !== -1) {
                pool.splice(place, 1); // used: it can't serve this word twice
            } else {
                spelled = false; // no copy of this letter is left
                break;
            }
        }
        if (spelled) total += word.length;
    }
    return total;
}
