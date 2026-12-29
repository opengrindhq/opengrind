/**
 * @param {string} s
 * @return {boolean}
 */
function isSubstringPresent(s) {
    const backward = s.split('').reverse().join('');
    const pieces = [];
    const others = [];
    for (let i = 0; i + 1 < s.length; i++) {
        pieces.push(s.slice(i, i + 2));
        others.push(backward.slice(i, i + 2));
    }
    for (let i = 0; i < pieces.length; i++) {
        for (let j = 0; j < others.length; j++) {
            if (pieces[i] === others[j]) return true;
        }
    }
    return false;
}
