/**
 * @param {string} s
 * @param {string} part
 * @return {string}
 */
function removeOccurrences(s, part) {
    while (s.includes(part)) {
        const i = s.indexOf(part);
        const end = i + part.length;
        s = s.slice(0, i) + s.slice(end);
    }
    return s;
}
