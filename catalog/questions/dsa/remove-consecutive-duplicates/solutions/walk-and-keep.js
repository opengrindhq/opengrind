/**
 * @param {string} s
 * @return {string}
 */
function removeConsecutiveDuplicates(s) {
    const kept = [];
    function walk(i) {
        if (i === s.length) return;
        // A letter that matches the one before it in the original string continues a run, so it goes.
        if (i === 0 || s[i] !== s[i - 1]) kept.push(s[i]);
        walk(i + 1);
    }
    walk(0);
    return kept.join("");
}
