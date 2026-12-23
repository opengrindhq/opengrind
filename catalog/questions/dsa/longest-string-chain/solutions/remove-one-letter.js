/**
 * @param {string[]} words
 * @return {number}
 */
function longestStrChain(words) {
    const ordered = [...words].sort((a, b) => a.length - b.length);
    const best = new Map(); // word -> the longest chain that ends at it
    let answer = 0;
    for (const word of ordered) {
        const shorter = [];
        for (let i = 0; i < word.length; i++) {
            shorter.push(word.slice(0, i) + word.slice(i + 1));
        }
        let top = 1; // the word alone
        for (const parent of shorter) {
            if (best.has(parent)) {
                top = Math.max(top, best.get(parent) + 1);
            }
        }
        const value = Math.max(best.get(word) || 0, top);
        best.set(word, value);
        answer = Math.max(answer, value);
    }
    return answer;
}
