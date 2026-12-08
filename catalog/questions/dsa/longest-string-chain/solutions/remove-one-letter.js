/**
 * @param {string[]} words
 * @return {number}
 */
function longestStrChain(words) {
    const ordered = [...words].sort((a, b) => a.length - b.length);
    const best = new Map();
    let answer = 0;
    for (const word of ordered) {
        let top = 1;
        for (let i = 0; i < word.length; i++) {
            const shorter = word.slice(0, i) + word.slice(i + 1);
            if (best.has(shorter)) {
                top = Math.max(top, best.get(shorter) + 1);
            }
        }
        const value = Math.max(best.get(word) || 0, top);
        best.set(word, value);
        answer = Math.max(answer, value);
    }
    return answer;
}
