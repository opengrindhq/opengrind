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
        if (k > 1 && limit - 3 - widthK - String(k - 1).length < 1) continue;
        const fullLetters = (k - 1) * (limit - 3 - widthK) - digitSum;
        const lastLetters = total - fullLetters;
        if (lastLetters >= 1 && lastLetters <= limit - 3 - 2 * widthK) {
            const pieces = [];
            let start = 0;
            for (let i = 1; i < k; i++) {
                const size = limit - 3 - widthK - String(i).length;
                pieces.push(message.slice(start, start + size) + `<${i}/${k}>`);
                start += size;
            }
            pieces.push(message.slice(start) + `<${k}/${k}>`);
            return pieces;
        }
    }
    return [];
}
