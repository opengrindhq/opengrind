function rowWithMostOnes(mat) {
    let bestRow = -1;
    let bestOnes = 0;
    for (let r = 0; r < mat.length; r++) {
        let ones = 0;
        for (const cell of mat[r]) ones += cell;
        if (ones > bestOnes) {
            bestRow = r;
            bestOnes = ones;
        }
    }
    return bestRow;
}
