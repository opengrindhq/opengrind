/**
 * @param {string} s
 * @return {string}
 */
function mostFrequentChar(s) {
    const counts = new Array(128).fill(0);
    for (let i = 0; i < s.length; i++) counts[s.charCodeAt(i)]++;
    let best = s[0];
    for (let i = 0; i < s.length; i++) {
        if (counts[s.charCodeAt(i)] > counts[best.charCodeAt(0)]) best = s[i];
    }
    return best;
}
