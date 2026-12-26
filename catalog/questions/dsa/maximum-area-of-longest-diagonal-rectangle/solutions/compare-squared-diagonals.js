/**
 * @param {number[][]} dimensions
 * @return {number}
 */
function areaOfMaxDiagonal(dimensions) {
    let bestSquareSum = -1, bestArea = 0;
    for (const [length, width] of dimensions) {
        const squareSum = length * length + width * width;
        const area = length * width;
        if (squareSum > bestSquareSum || (squareSum === bestSquareSum && area > bestArea)) {
            bestSquareSum = squareSum;
            bestArea = area;
        }
    }
    return bestArea;
}
