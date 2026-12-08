/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function longestSubsequenceRepeatedK(s, k) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    let letters = [];
    for (let c = 0; c < 26; c++) {
        if (counts[c] >= k) letters.push(String.fromCharCode(97 + c));
    }
    const repeats = (seq) => {
        let pos = 0;
        for (let r = 0; r < k; r++) {
            for (const ch of seq) {
                pos = s.indexOf(ch, pos);
                if (pos < 0) return false;
                pos++;
            }
        }
        return true;
    };
    let best = "";
    let level = [""];
    while (level.length > 0) {
        const survivors = [];
        for (const seq of level) {
            for (const ch of letters) {
                const cand = seq + ch;
                if (repeats(cand)) survivors.push(cand);
            }
        }
        for (const cand of survivors) {
            if (cand.length > best.length || (cand.length === best.length && cand > best)) best = cand;
        }
        level = survivors;
    }
    return best;
}
