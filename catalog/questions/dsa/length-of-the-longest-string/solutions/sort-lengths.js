/**
 * @param {string[]} strings
 * @return {number}
 */
function maxLength(strings) {
    const lengths = strings.map((s) => s.length);
    const ordered = [...lengths].sort((a, b) => a - b);
    const longest = ordered[ordered.length - 1]; // smallest first, so the largest length is last
    return longest;
}
