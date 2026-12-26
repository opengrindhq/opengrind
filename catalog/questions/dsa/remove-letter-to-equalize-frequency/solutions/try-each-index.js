/**
 * @param {string} word
 * @return {boolean}
 */
function equalFrequency(word) {
    for (let i = 0; i < word.length; i++) {
        const rest = word.slice(0, i) + word.slice(i + 1);
        const counts = new Map();
        for (const ch of rest) counts.set(ch, (counts.get(ch) || 0) + 1);
        if (new Set(counts.values()).size === 1) return true;
    }
    return false;
}
