/**
 * @param {string[]} words
 * @return {number}
 */
function minimumLengthEncoding(words) {
    const unique = [...new Set(words)]; // each word once, in the order given
    let total = 0;
    for (let i = 0; i < unique.length; i++) {
        const word = unique[i];
        let inside = false;
        for (let j = 0; j < unique.length; j++) {
            const other = unique[j];
            if (i !== j && other.endsWith(word)) {
                inside = true;
                break;
            }
        }
        if (!inside) {
            const cost = word.length + 1;
            total += cost;
        }
    }
    return total;
}
