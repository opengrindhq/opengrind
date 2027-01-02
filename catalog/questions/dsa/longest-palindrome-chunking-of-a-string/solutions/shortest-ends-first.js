/**
 * @param {string} text
 * @return {number}
 */
function longestDecomposition(text) {
    let left = 0, right = text.length;  // the letters from left up to, not including, right are still uncut
    let size = 1;
    let count = 0;
    while (left < right) {
        if (size > Math.floor((right - left) / 2)) {
            count += 1;  // no two ends match, so what is left is one piece
            break;
        }
        const first = text.slice(left, left + size);
        const last = text.slice(right - size, right);
        if (first === last) {
            count += 2;
            left += size;
            right -= size;
            size = 1;
        } else {
            size += 1;
        }
    }
    return count;
}
