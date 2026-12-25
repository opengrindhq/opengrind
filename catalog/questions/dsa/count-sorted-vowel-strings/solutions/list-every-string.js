/**
 * @param {number} n
 * @return {number}
 */
function countVowelStrings(n) {
    // How many ways `length` letters that end in vowel `last` can grow to n letters.
    function extend(length, last) {
        if (length === n) return 1;
        let count = 0;
        for (let v = last; v < 5; v++) {  // never back to an earlier vowel
            count += extend(length + 1, v);
        }
        return count;
    }

    let total = 0;
    for (let first = 0; first < 5; first++) {
        const found = extend(1, first);
        total += found;
    }
    return total;
}
