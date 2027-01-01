/**
 * @param {string} word
 * @return {number}
 */
function numberOfSpecialChars(word) {
    const special = [];
    for (const c of word) {
        const capital = c.toUpperCase();
        // Start only from a lowercase letter that isn't counted yet.
        if (c === capital || special.includes(c)) continue;
        for (const other of word) {
            if (other === capital) {
                special.push(c);
                break;
            }
        }
    }
    return special.length;
}
