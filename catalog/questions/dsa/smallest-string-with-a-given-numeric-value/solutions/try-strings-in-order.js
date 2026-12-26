/**
 * @param {number} n
 * @param {number} k
 * @return {string}
 */
function getSmallestString(n, k) {
    // Go through every string of length n in dictionary order and return the first one with the right total.
    const letters = new Array(n).fill("a");
    while (true) {
        let total = 0;
        for (const c of letters) total += c.charCodeAt(0) - 96;
        if (total === k) return letters.join("");
        // The next string: each 'z' at the end goes back to 'a', and the letter before them moves up by one.
        let i = n - 1;
        while (i >= 0 && letters[i] === "z") {
            letters[i] = "a";
            i--;
        }
        if (i < 0) return "";
        letters[i] = String.fromCharCode(letters[i].charCodeAt(0) + 1);
    }
}
