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
        // Starts after p1: the new copy is alone. Starts after p2, up to p1: the copy at p1 was alone and no longer is.
        const gained = i - p1, lost = p1 - p2;
        running += gained - lost;
        total += running;
        last[c] = [i, p1];
    }
    return total;
}
