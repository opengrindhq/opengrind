/**
 * @param {number[][]} nums
 * @return {number[]}
 */
function smallestRange(nums) {
    // The position of the first number at low or above, or row.length when there is none.
    const firstAtOrAbove = (row, low) => {
        let from = 0, to = row.length;
        while (from < to) {
            const middle = (from + to) >> 1;
            if (row[middle] < low) from = middle + 1;
            else to = middle;
        }
        return from;
    };
    const lows = [...new Set(nums.flat())].sort((a, b) => a - b);
    // [width, low, high] of the narrowest range so far.
    let best = null;
    for (const low of lows) {
        // In each list, pick the first number at low or above.
        const picks = [];
        for (let i = 0; i < nums.length; i++) {
            const row = nums[i];
            const at = firstAtOrAbove(row, low);
            if (at === row.length) break;
            picks.push(row[at]);
        }
        if (picks.length < nums.length) continue;
        const high = Math.max(...picks);
        const width = high - low;
        if (best === null || width < best[0] || (width === best[0] && low < best[1])) {
            best = [width, low, high];
        }
    }
    return [best[1], best[2]];
}
