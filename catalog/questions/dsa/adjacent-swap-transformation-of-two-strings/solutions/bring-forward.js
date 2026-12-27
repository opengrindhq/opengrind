/**
 * @param {string} source
 * @param {string} target
 * @return {string[]}
 */
function adjacentSwapPath(source, target) {
    if ([...source].sort().join('') !== [...target].sort().join('')) return [];
    const s = source.split('');
    const states = [source];
    for (let i = 0; i < target.length; i++) {
        const ch = target[i];
        let found = i;
        while (s[found] !== ch) found++;
        let j = found;
        while (j > i) {
            [s[j - 1], s[j]] = [s[j], s[j - 1]];
            j--;
            states.push(s.join(''));
        }
    }
    return states;
}
