/**
 * @param {string} s
 * @param {number} k
 * @param {string} letter
 * @param {number} repetition
 * @return {string}
 */
function smallestSubsequence(s, k, letter, repetition) {
    const n = s.length;
    const spots = []; // where the copies of letter stand
    for (let i = 0; i < n; i++) {
        if (s[i] === letter) spots.push(i);
    }
    const picks = [];
    let got = 0; // copies of letter picked so far
    let start = 0; // the first position this place may use
    for (let place = 0; place < k; place++) {
        const after = k - place - 1; // places still to fill after this one
        const owed = repetition - got; // copies the quota still needs
        const room = n - after - 1; // a pick past here leaves too few characters
        let last = room;
        if (owed > 0) {
            last = Math.min(last, spots[spots.length - owed]); // a pick past here leaves too few copies
        }
        let best = -1;
        for (let i = start; i <= last; i++) {
            if (owed > after && s[i] !== letter) continue; // every place left must hold letter
            if (best === -1 || s[i] < s[best]) best = i;
        }
        picks.push(s[best]);
        if (s[best] === letter) got++;
        start = best + 1;
    }
    return picks.join("");
}
