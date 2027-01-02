/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function longestSubsequenceRepeatedK(s, k) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    // Only letters that appear at least k times can be part of an answer.
    const letters = [];
    for (let c = 0; c < 26; c++) {
        if (counts[c] >= k) letters.push(String.fromCharCode(97 + c));
    }
    let best = "";
    let level = [""];
    while (level.length > 0) {
        // A string that repeats k times has a prefix that does too, so only survivors get extended.
        const survivors = [];
        for (const seq of level) {
            for (const ch of letters) {
                const cand = seq + ch;
                const wanted = cand.repeat(k);
                const spots = earliestSpots(s, wanted);
                const fits = spots.length === wanted.length;
                if (fits) survivors.push(cand);
            }
        }
        for (const kept of survivors) {
            if (kept.length > best.length || (kept.length === best.length && kept > best)) best = kept;
        }
        level = survivors;
    }
    return best;
}

// Where each letter of wanted is found in s, always the earliest one left. Stops at the first letter not found.
function earliestSpots(s, wanted) {
    const spots = [];
    let spot = -1;
    for (const ch of wanted) {
        spot = s.indexOf(ch, spot + 1);
        if (spot < 0) break;
        spots.push(spot);
    }
    return spots;
}
