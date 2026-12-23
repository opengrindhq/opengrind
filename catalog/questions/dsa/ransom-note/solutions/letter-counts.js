/**
 * @param {string} ransomNote
 * @param {string} magazine
 * @return {boolean}
 */
function canConstruct(ransomNote, magazine) {
    const available = new Array(26).fill(0); // how many of each letter are left, a to z
    for (const letter of magazine) {
        available[letter.charCodeAt(0) - 97]++;
    }
    for (const letter of ransomNote) {
        const slot = letter.charCodeAt(0) - 97;
        if (available[slot] === 0) {
            return false; // every copy is used, or there never was one
        }
        available[slot]--;
    }
    return true;
}
