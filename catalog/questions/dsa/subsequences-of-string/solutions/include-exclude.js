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
        build(i + 1);
        chosen.push(s[i]);
        build(i + 1);
        chosen.pop();
    }
    build(0);
    return result;
}
