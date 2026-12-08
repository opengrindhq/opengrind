/**
 * @param {string} text
 * @return {string}
 */
function arrangeWords(text) {
    const words = text.split(" ");
    let longest = 0;
    for (const w of words) longest = Math.max(longest, w.length);
    // Words go into the bucket for their length in reading order, so equal-length words keep their order.
    const buckets = Array.from({ length: longest + 1 }, () => []);
    for (const w of words) buckets[w.length].push(w.toLowerCase());
    const result = buckets.flat().join(" ");
    return result[0].toUpperCase() + result.slice(1);
}
