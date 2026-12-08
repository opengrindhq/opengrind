/**
 * @param {string} s
 * @return {number}
 */
function uniqueLetterString(s) {
    // last[c] holds the positions of the two most recent copies of letter c, newest first.
    const last = Array.from({ length: 26 }, () => [-1, -1]);
    let running = 0, total = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s.charCodeAt(i) - 65;
        const [p1, p2] = last[c];
        running += (i - p1) - (p1 - p2);
        total += running;
        last[c] = [i, p1];
    }
    return total;
}
