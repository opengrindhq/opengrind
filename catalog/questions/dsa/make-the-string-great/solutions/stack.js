/**
 * @param {string} s
 * @return {string}
 */
function makeGood(s) {
    const kept = [];
    for (const ch of s) {
        const top = kept[kept.length - 1];
        if (top !== undefined && top !== ch && top.toLowerCase() === ch.toLowerCase()) {
            kept.pop();
        } else {
            kept.push(ch);
        }
    }
    return kept.join("");
}
