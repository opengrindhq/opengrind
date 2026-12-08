/**
 * @param {number} n
 * @param {number[][]} rectangles
 * @return {boolean}
 */
function checkValidCuts(n, rectangles) {
    // Count the places along one direction where a line fits: every block so far ends before the next one starts.
    const linesBetween = (lo, hi) => {
        const blocks = [...rectangles].sort((a, b) => a[lo] - b[lo]);
        let furthest = blocks[0][hi];
        let places = 0;
        for (let i = 1; i < blocks.length; i++) {
            if (blocks[i][lo] >= furthest) places++;
            furthest = Math.max(furthest, blocks[i][hi]);
        }
        return places;
    };
    return linesBetween(0, 2) >= 2 || linesBetween(1, 3) >= 2;
}
