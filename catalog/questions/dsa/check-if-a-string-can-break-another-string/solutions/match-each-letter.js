// Can x, rearranged, be level with or later than y at every position?
function canBreak(x, y) {
    const used = new Array(x.length).fill(false);
    for (let i = 0; i < y.length; i++) {
        let best = -1; // the earliest unused letter of x that is not earlier than y[i]
        for (let j = 0; j < x.length; j++) {
            if (!used[j] && x[j] >= y[i] && (best === -1 || x[j] < x[best])) best = j;
        }
        if (best === -1) return false;
        used[best] = true;
    }
    return true;
}

/**
 * @param {string} s1
 * @param {string} s2
 * @return {boolean}
 */
function checkIfCanBreak(s1, s2) {
    return canBreak(s1, s2) || canBreak(s2, s1);
}
