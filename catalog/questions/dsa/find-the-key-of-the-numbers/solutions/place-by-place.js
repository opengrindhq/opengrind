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
        const smallest = Math.min(
            Math.floor(num1 / place) % 10,
            Math.floor(num2 / place) % 10,
            Math.floor(num3 / place) % 10
        );
        key = key * 10 + smallest;
    }
    return key;
}
