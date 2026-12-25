/**
 * @param {number} n
 * @param {number[][]} rectangles
 * @return {boolean}
 */
function checkValidCuts(n, rectangles) {
    // Count the places along one direction where a line fits: every earlier block has ended by the time the next one starts.
    const linesBetween = (lo, hi) => {
        const blocks = [...rectangles].sort((a, b) => a[lo] - b[lo]);
        let places = 0;
        let furthest = blocks[0][hi];
        for (let i = 1; i < blocks.length; i++) {
            const start = blocks[i][lo], reached = furthest;
            if (start >= reached) places++;
            furthest = Math.max(reached, blocks[i][hi]);
        }
        return places;
    };
    return linesBetween(0, 2) >= 2 || linesBetween(1, 3) >= 2;
}
