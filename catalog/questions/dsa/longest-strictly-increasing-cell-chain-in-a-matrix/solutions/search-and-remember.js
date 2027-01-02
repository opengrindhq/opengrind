/**
 * @param {number[][]} mat
 * @return {number}
 */
function maxIncreasingCells(mat) {
    const rows = mat.length;
    const cols = mat[0].length;
    // Longest chain starting at each cell, 0 until it is worked out.
    const chain = Array.from({ length: rows }, () => new Array(cols).fill(0));

    function longestFrom(r, c) {
        if (chain[r][c] > 0) return chain[r][c];
        const jumps = [];
        for (let other = 0; other < cols; other++) {
            if (mat[r][other] > mat[r][c]) jumps.push([r, other]);
        }
        for (let other = 0; other < rows; other++) {
            if (mat[other][c] > mat[r][c]) jumps.push([other, c]);
        }
        let bestNext = 0;
        for (const [nextR, nextC] of jumps) bestNext = Math.max(bestNext, longestFrom(nextR, nextC));
        const length = 1 + bestNext;
        chain[r][c] = length;
        return length;
    }

    let answer = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) answer = Math.max(answer, longestFrom(r, c));
    }
    return answer;
}
