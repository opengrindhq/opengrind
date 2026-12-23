/**
 * @param {string} ransomNote
 * @param {string} magazine
 * @return {boolean}
 */
function canConstruct(ransomNote, magazine) {
    const available = [...magazine]; // the letters nobody has used yet
    for (const letter of ransomNote) {
        const place = available.indexOf(letter);
        if (place === -1) {
            return false; // no copy of this letter is left
        }
        available.splice(place, 1); // used: it can't serve another letter
    }
    return true;
}
