/**
 * @param {string} s
 * @return {string}
 */
function removeConsecutiveDuplicates(s) {
    const kept = [];
    function walk(i) {
        if (i === s.length) return;
        // A letter equal to the one right before it in the original string is a repeat, so it is skipped.
        if (i === 0 || s[i] !== s[i - 1]) kept.push(s[i]);
        walk(i + 1);
    }
    walk(0);
    return kept.join("");
}
