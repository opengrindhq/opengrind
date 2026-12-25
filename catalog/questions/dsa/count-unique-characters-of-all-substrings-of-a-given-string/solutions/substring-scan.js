/**
 * @param {string} s
 * @return {number}
 */
function uniqueLetterString(s) {
    const n = s.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        const counts = new Array(26).fill(0);
        let unique = 0;
        for (let j = i; j < n; j++) {
            const c = s.charCodeAt(j) - 65;
            counts[c]++;
            if (counts[c] === 1) unique++;
            else if (counts[c] === 2) unique--;
            total += unique;
        }
    }
    return total;
}
