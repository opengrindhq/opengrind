/**
 * @param {string} text
 * @return {string}
 */
function arrangeWords(text) {
    const words = text.split(" ");
    let longest = 0;
    for (const word of words) longest = Math.max(longest, word.length);
    const buckets = Array.from({ length: longest + 1 }, () => []);
    // Words go into the bucket for their length in reading order, so equal-length words keep their order.
    for (const word of words) {
        const length = word.length;
        const lowered = word.toLowerCase();
        buckets[length].push(lowered);
    }
    const ordered = [];
    for (let size = 1; size <= longest; size++) {
        for (const word of buckets[size]) ordered.push(word);
    }
    const sentence = ordered.join(" ");
    const result = sentence[0].toUpperCase() + sentence.slice(1);
    return result;
}
