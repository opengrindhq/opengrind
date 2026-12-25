/**
 * @param {number} n
 * @return {number}
 */
function countStrings(n) {
    const s = new Array(n).fill('a');

    function count(wanted) {
        let found = 0;
        for (const letter of s) if (letter === wanted) found++;
        return found;
    }

    // Fills every place from k on in every way, and counts the valid strings.
    function countRest(k) {
        if (k === n) return count('b') <= 1 && count('c') <= 2 ? 1 : 0;
        let kept = 0;
        for (const next of 'abc') {
            s[k] = next;
            kept += countRest(k + 1);
        }
        return kept;
    }

    let total = 0;
    for (const first of 'abc') {
        s[0] = first;
        const kept = countRest(1);  // valid strings that start with this letter
        total += kept;
    }
    return total % 1000000007;
}
