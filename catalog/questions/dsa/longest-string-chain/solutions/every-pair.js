function isParent(shorter, longer) {
    if (shorter.length !== longer.length - 1) return false;
    for (let i = 0; i < longer.length; i++) {
        if (longer.slice(0, i) + longer.slice(i + 1) === shorter) return true;
    }
    return false;
}

/**
 * @param {string[]} words
 * @return {number}
 */
function longestStrChain(words) {
    // Each different word once, shortest first.
    const ordered = [...new Set(words)].sort((a, b) => a.length - b.length);
    const best = new Map();
    let answer = 0;
    for (const word of ordered) {
        const parents = ordered.filter((other) => isParent(other, word));
        let top = 1;
        for (const parent of parents) {
            top = Math.max(top, best.get(parent) + 1);
        }
        best.set(word, top);
        answer = Math.max(answer, top);
    }
    return answer;
}
