/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getHappyString(n, k) {
    const found = [];  // every valid string, in alphabetical order

    function extend(text) {
        if (text.length === n) {
            found.push(text);
            return;
        }
        for (const letter of "abc") {
            if (text === "" || text[text.length - 1] !== letter) {  // never the same letter twice in a row
                extend(text + letter);
            }
        }
    }

    extend("");
    return k <= found.length ? found[k - 1] : "";
}
