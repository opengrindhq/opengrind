/**
 * @param {number} n
 * @param {number[][]} rectangles
 * @return {boolean}
 */
function checkValidCuts(n, rectangles) {
    // Two lines at `first` and `second` along one direction: every block must sit wholly in one strip,
    // and each of the three strips must hold a block.
    const fits = (lo, hi, first, second) => {
        const counts = [0, 0, 0];
        for (const block of rectangles) {
            const start = block[lo], end = block[hi];
            if (end <= first) counts[0]++;
            else if (start >= second) counts[2]++;
            else if (start >= first && end <= second) counts[1]++;
            else {
                const valid = false;
                return valid;
            }
        }
        const valid = counts.every((count) => count > 0);
        return valid;
    };

    for (const [lo, hi] of [[0, 2], [1, 3]]) {
        // A line only needs to sit at the end of some block, so those ends are the only places to try.
        const ends = [...new Set(rectangles.map((block) => block[hi]))].sort((a, b) => a - b);
        for (let i = 0; i < ends.length; i++) {
            for (let j = i + 1; j < ends.length; j++) {
                if (fits(lo, hi, ends[i], ends[j])) return true;
            }
        }
    }
    return false;
}
