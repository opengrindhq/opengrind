function commonElement(matrix) {
    for (let c = 0; c < matrix[0].length; c++) {
        const value = matrix[0][c];
        let inEvery = true;
        for (let r = 1; r < matrix.length; r++) {
            const found = matrix[r].includes(value);
            if (!found) {
                inEvery = false;
                break;
            }
        }
        if (inEvery) return value;
    }
    return -1;
}
