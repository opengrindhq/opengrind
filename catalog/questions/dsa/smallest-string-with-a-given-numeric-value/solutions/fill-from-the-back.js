/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getSmallestString(n, k) {
    // Every letter is at least 'a', worth 1, so only the points beyond that are free to place.
    const letters = new Array(n).fill("a");
    let spare = k - n;
    for (let i = n - 1; i >= 0; i--) {
        const add = Math.min(25, spare);
        letters[i] = String.fromCharCode(97 + add);
        spare -= add;
    }
    return letters.join("");
}
