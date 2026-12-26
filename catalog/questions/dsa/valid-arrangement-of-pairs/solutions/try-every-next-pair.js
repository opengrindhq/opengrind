/**
 * @param {number[][]} pairs
 * @return {number[][]}
 */
function validArrangement(pairs) {
    const used = new Array(pairs.length).fill(false);
    const arrangement = [];

    function extend(end) {
        if (arrangement.length === pairs.length) {
            return true;
        }
        for (let i = 0; i < pairs.length; i++) {
            const [start, finish] = pairs[i];
            if (used[i] || (arrangement.length > 0 && start !== end)) {
                continue;
            }
            used[i] = true;
            arrangement.push([start, finish]);
            if (extend(finish)) {
                return true;
            }
            arrangement.pop();
            used[i] = false;
        }
        return false;
    }

    extend(null);
    return arrangement;
}
