/**
 * @param {string[][]} matrix
 * @return {number}
 */
function maximalRectangle(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    let best = 0;
    for (let r1 = 0; r1 < rows; r1++) {
        for (let c1 = 0; c1 < cols; c1++) {
            let largest = 0; // the largest rectangle with this top-left corner
            let tall = 0;
            let wide = 0;
            for (let r2 = r1; r2 < rows; r2++) {
                for (let c2 = c1; c2 < cols; c2++) {
                    if (onlyOnes(matrix, r1, c1, r2, c2)) {
                        const height = r2 - r1 + 1;
                        const width = c2 - c1 + 1;
                        const area = height * width;
                        if (area > largest) {
                            largest = area;
                            tall = height;
                            wide = width;
                        }
                    }
                }
            }
            best = Math.max(best, largest);
        }
    }
    return best;
}

function onlyOnes(matrix, r1, c1, r2, c2) {
    for (let r = r1; r <= r2; r++) {
        for (let c = c1; c <= c2; c++) {
            if (matrix[r][c] !== "1") return false;
        }
    }
    return true;
}
