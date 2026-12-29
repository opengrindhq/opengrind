/**
 * @param {number[][]} intervals
 * @return {number[]}
 */
function paintNewArea(intervals) {
    const painted = new Set();
    const result = [];
    for (const [start, end] of intervals) {
        const fresh = [];
        for (let x = start; x < end; x++) {
            if (!painted.has(x)) fresh.push(x);
        }
        for (const x of fresh) painted.add(x);
        result.push(fresh.length);
    }
    return result;
}
