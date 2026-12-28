/**
 * @param {string} message
 * @param {number} limit
 * @return {string[]}
 */
function splitMessage(message, limit) {
    const total = message.length;
    let digitSum = 0;  // digits in the piece numbers 1 to k - 1
    for (let k = 1; k <= total; k++) {
        if (k > 1) digitSum += String(k - 1).length;
        const widthK = String(k).length;
        // Piece i carries the tag "<i/k>", which is 3 + digits(i) + digits(k) characters.
        // Pieces 1 to k - 1 are exactly full, so the widest tag, piece k - 1's, must leave room for a letter.
        if (k > 1 && limit - 3 - widthK - String(k - 1).length < 1) continue;
        const fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
        const lastRoom = limit - 3 - 2 * widthK;
        const capacity = fullLetters + lastRoom;
        // The last piece must get at least one letter, and no more than it has room for.
        if (fullLetters < total && total <= capacity) {
            const pieces = [];
            let start = 0;
            for (let i = 1; i < k; i++) {
                const size = limit - 3 - widthK - String(i).length;
                const letters = message.slice(start, start + size);
                pieces.push(letters + `<${i}/${k}>`);
                start += size;
            }
            pieces.push(message.slice(start) + `<${k}/${k}>`);
            return pieces;
        }
    }
    return [];
}
