/**
 * @param {number[][]} matrix
 * @return {number}
 */
function digitCubeTotal(matrix) {
    let total = 0;
    let found = false;
    for (let i = 0; i < matrix.length; i++) {
        for (let j = 0; j < matrix[i].length; j++) {
            const value = matrix[i][j];
            let cubes = 0;
            for (let t = value; t > 0; t = Math.floor(t / 10)) {
                const d = t % 10;
                cubes += d * d * d;
            }
            if (cubes === value) {
                total += i * i + j * j;
                found = true;
            }
        }
    }
    return found ? total : -1;
}
