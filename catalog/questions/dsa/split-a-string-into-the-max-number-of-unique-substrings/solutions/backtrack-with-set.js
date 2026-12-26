/**
 * @param {string} s
 * @return {number}
 */
function maxUniqueSplit(s) {
    const seen = new Set();
    let best = 0;
    const extend = (start, pieces) => {
        const left = s.length - start;  // letters still to cut
        if (left === 0) {
            best = Math.max(best, pieces);
            return;
        }
        for (let end = start + 1; end <= s.length; end++) {
            const piece = s.slice(start, end);
            if (seen.has(piece)) continue;
            seen.add(piece);
            extend(end, pieces + 1);
            seen.delete(piece);
        }
    };
    extend(0, 0);
    return best;
}
