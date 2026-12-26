/**
 * @param {string} s
 * @return {string[]}
 */
function subsequences(s) {
    const result = [];
    const chosen = [];
    function build(i) {
        if (i === s.length) {
            if (chosen.length > 0) result.push(chosen.join(''));
            return;
        }
        build(i + 1); // drop this letter
        chosen.push(s[i]); // keep this letter
        build(i + 1);
        chosen.pop(); // take it back off
    }
    build(0);
    return result;
}
