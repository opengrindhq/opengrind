/**
 * @param {string[]} words
 * @return {string}
 */
function oddString(words) {
    const keys = words.map((w) => {
        const gaps = [];
        for (let i = 0; i + 1 < w.length; i++) {
            gaps.push(w.charCodeAt(i + 1) - w.charCodeAt(i));
        }
        return gaps.join(",");
    });
    const counts = new Map();
    for (const key of keys) {
        counts.set(key, (counts.get(key) || 0) + 1);
    }
    for (let i = 0; i < words.length; i++) {
        if (counts.get(keys[i]) === 1) return words[i];
    }
    return "";
}
