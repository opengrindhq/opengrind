/**
 * @param {number[][]} matrix
 * @return {void}
 */
function rotate(matrix) {
    const size = matrix.length;
    for (let layer = 0; layer < Math.floor(size / 2); layer++) {
        const last = size - 1 - layer;
        for (let offset = 0; offset < last - layer; offset++) {
            const top = matrix[layer][layer + offset];
            matrix[layer][layer + offset] = matrix[last - offset][layer];
            matrix[last - offset][layer] = matrix[last][last - offset];
            matrix[last][last - offset] = matrix[layer + offset][last];
            matrix[layer + offset][last] = top;
        }
    }
}
