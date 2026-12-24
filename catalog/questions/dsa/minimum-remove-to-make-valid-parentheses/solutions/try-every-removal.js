/**
 * @param {string} s
 * @return {string}
 */
function minRemoveToMakeValid(s) {
    const brackets = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "(" || s[i] === ")") brackets.push(i);
    }
    let fewest = brackets.length + 1;  // more than there are, so the first valid string always beats it
    let best = "";
    for (let mask = 0; mask < 2 ** brackets.length; mask++) {
        const drop = new Set();
        for (let b = 0; b < brackets.length; b++) {
            if ((mask >> b) & 1) drop.add(brackets[b]);
        }
        const removed = drop.size;
        if (removed >= fewest) continue;
        let kept = "";
        for (let i = 0; i < s.length; i++) {
            if (!drop.has(i)) kept += s[i];
        }
        let depth = 0;
        for (const c of kept) {
            if (c === "(") {
                depth++;
            } else if (c === ")") {
                depth--;
                if (depth < 0) break;  // a closing bracket with nothing open before it
            }
        }
        if (depth === 0) {
            fewest = removed;
            best = kept;
        }
    }
    return best;
}
