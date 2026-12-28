/**
 * @param {string[]} words
 * @return {number}
 */
function minimizeConcatenatedLength(words) {
    const INF = Infinity;
    const newTable = () => Array.from({length: 26}, () => new Array(26).fill(INF));
    const code = (letter) => letter.charCodeAt(0) - 97;
    // best[a][b]: length of the shortest joined string that starts with letter a and ends with letter b.
    let best = newTable();
    best[code(words[0][0])][code(words[0][words[0].length - 1])] = words[0].length;
    for (const word of words.slice(1)) {
        const f = code(word[0]), l = code(word[word.length - 1]), m = word.length;
        const before = best;
        best = newTable();
        for (let first = 0; first < 26; first++) {
            for (let last = 0; last < 26; last++) {
                const cost = before[first][last];
                if (cost === INF) continue;

                // The word goes on the right: the string keeps its first letter and ends with the word's last.
                const rightShared = last === f ? 1 : 0;
                const right = cost + m - rightShared;
                const rightHeld = best[first][l];
                best[first][l] = Math.min(rightHeld, right);

                // The word goes on the left: the string starts with the word's first letter and keeps its last.
                const leftShared = l === first ? 1 : 0;
                const left = cost + m - leftShared;
                const leftHeld = best[f][last];
                best[f][last] = Math.min(leftHeld, left);
            }
        }
    }
    let answer = INF;
    for (const row of best) for (const length of row) answer = Math.min(answer, length);
    return answer;
}
