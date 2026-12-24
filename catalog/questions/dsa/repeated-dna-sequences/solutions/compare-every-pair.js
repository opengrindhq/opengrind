/**
 * @param {string} s
 * @return {string[]}
 */
function findRepeatedDnaSequences(s) {
    const windows = [];
    for (let i = 0; i + 10 <= s.length; i++) {
        windows.push(s.slice(i, i + 10));
    }
    const out = [];
    for (let i = 0; i < windows.length; i++) {
        for (let j = i + 1; j < windows.length; j++) {
            if (windows[i] === windows[j] && !out.includes(windows[i])) {
                out.push(windows[i]);
            }
        }
    }
    return out;
}
