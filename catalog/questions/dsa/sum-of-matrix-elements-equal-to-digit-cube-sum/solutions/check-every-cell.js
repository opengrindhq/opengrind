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
            for (let rest = value; rest > 0; rest = Math.floor(rest / 10)) {
                const digit = rest % 10;
                const cube = digit * digit * digit;
                cubes += cube;
            }
            if (cubes === value) {
                const added = i * i + j * j;
                total += added;
                found = true;
            }
        }
    }
    return found ? total : -1;
}
