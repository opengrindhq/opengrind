/**
 * @param {string} word
 * @return {boolean}
 */
function equalFrequency(word) {
    const counts = new Array(26).fill(0);
    for (const ch of word) counts[ch.charCodeAt(0) - 97]++;
    for (let c = 0; c < 26; c++) {
        if (counts[c] === 0) continue;
        counts[c]--;
        const present = new Set(counts.filter((n) => n > 0));
        counts[c]++;
        if (present.size === 1) return true;
    }
    return false;
}

for(const w of require('fs').readFileSync(0,'utf8').split('\n').filter(Boolean))console.log(equalFrequency(w));