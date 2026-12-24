/**
 * @param {string} paragraph
 * @param {string[]} banned
 * @return {string}
 */
function mostCommonWord(paragraph, banned) {
    const bannedSet = new Set(banned);
    const counts = new Map();
    const text = paragraph.toLowerCase() + " ";
    let word = "";
    for (let i = 0; i < text.length; i++) {
        const ch = text[i];
        if (ch >= "a" && ch <= "z") {
            word += ch;
        } else if (word !== "") {
            if (!bannedSet.has(word)) counts.set(word, (counts.get(word) || 0) + 1);
            word = "";
        }
    }
    let best = "", bestCount = 0;
    for (const [w, c] of counts) {
        if (c > bestCount) {
            best = w;
            bestCount = c;
        }
    }
    return best;
}
