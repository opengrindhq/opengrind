/**
 * @param {number[][]} dimensions
 * @return {number}
 */
function areaOfMaxDiagonal(dimensions) {
    let bestDiagonal = -1, bestArea = 0;
    for (const [length, width] of dimensions) {
        const diagonal = length * length + width * width;
        const area = length * width;
        if (diagonal > bestDiagonal || (diagonal === bestDiagonal && area > bestArea)) {
            bestDiagonal = diagonal;
            bestArea = area;
        }
    }
    return bestArea;
}
