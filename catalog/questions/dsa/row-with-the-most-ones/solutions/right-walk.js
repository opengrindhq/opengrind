function rowWithMostOnes(mat) {
    let bestRow = -1;
    let bestOnes = 0;
    for (let r = 0; r < mat.length; r++) {
        const row = mat[r];
        const width = row.length;
        const j = width - bestOnes - 1;
        if (j < 0 || row[j] === 0) continue;
        let ones = bestOnes + 1;
        while (ones < width && row[width - ones - 1] === 1) ones++;
        bestRow = r;
        bestOnes = ones;
    }
    return bestRow;
}
