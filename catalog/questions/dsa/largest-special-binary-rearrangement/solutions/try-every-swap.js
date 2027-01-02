function touchingPairs(s) {
    const ends = new Array(s.length).fill(0);
    const waiting = [];
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "1") waiting.push(i);
        else if (waiting.length > 0) ends[waiting.pop()] = i + 1;
    }
    const pairs = [];
    for (let start = 0; start < s.length; start++) {
        const middle = ends[start];
        if (middle > 0 && middle < s.length && ends[middle] > 0) pairs.push([start, middle, ends[middle]]);
    }
    return pairs;
}

/**
 * @param {string} s
 * @return {string}
 */
function makeLargestSpecial(s) {
    const found = [s];
    const seen = new Set([s]);
    for (const current of found) {
        for (const [start, middle, end] of touchingPairs(current)) {
            const first = current.slice(start, middle);
            const second = current.slice(middle, end);
            const swapped = current.slice(0, start) + second + first + current.slice(end);
            if (!seen.has(swapped)) {
                seen.add(swapped);
                found.push(swapped);
            }
        }
    }
    let best = s;
    for (const candidate of found) {
        if (candidate > best) best = candidate;
    }
    return best;
}
