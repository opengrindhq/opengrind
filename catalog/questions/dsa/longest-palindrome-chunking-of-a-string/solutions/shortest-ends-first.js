/**
 * @param {string} text
 * @return {number}
 */
function longestDecomposition(text) {
    let count = 0;
    while (text.length > 0) {
        let matched = false;
        let size = 1;
        for (; size <= Math.floor(text.length / 2); size++) {
            if (text.slice(0, size) === text.slice(text.length - size)) {
                matched = true;
                break;
            }
        }
        if (!matched) {
            return count + 1;
        }
        count += 2;
        text = text.slice(size, text.length - size);
    }
    return count;
}
