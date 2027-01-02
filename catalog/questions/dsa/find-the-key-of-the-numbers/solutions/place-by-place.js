/**
 * @param {number} num1
 * @param {number} num2
 * @param {number} num3
 * @return {number}
 */
function generateKey(num1, num2, num3) {
    let key = 0;
    // Walk the places from thousands down to ones, so the key is built left to right.
    for (let place = 1000; place >= 1; place = Math.floor(place / 10)) {
        // Dividing drops every digit after this place, so the digit we want comes last.
        const fronts = [num1, num2, num3].map((num) => Math.floor(num / place));
        const digits = fronts.map((front) => front % 10);
        const smallest = Math.min(...digits);
        key = key * 10 + smallest;
    }
    return key;
}
