/**
 * @param {string} s
 * @param {string} p
 * @return {boolean}
 */
function hasMatch(s, p) {
    const star = p.indexOf("*");
    const head = p.slice(0, star);
    const tail = p.slice(star + 1);
    const start = s.indexOf(head);
    if (start === -1) {
        return false;
    }
    return s.indexOf(tail, start + head.length) !== -1;
}
