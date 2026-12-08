/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicates(s) {
    const kept = [];
    for (const ch of s) {
        // Only the last kept letter can sit next to ch, so it is the only one to check.
        if (kept.length > 0 && kept[kept.length - 1] === ch) {
            kept.pop();
        } else {
            kept.push(ch);
        }
    }
    return kept.join("");
}
