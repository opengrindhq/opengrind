/**
 * @param {string} s
 * @return {string}
 */
function lastSubstring(s) {
    let best = 0;
    for (let i = 1; i < s.length; i++) {
        const tail = s.slice(i), kept = s.slice(best);
        if (tail > kept) best = i;
    }
    return s.slice(best);
}
