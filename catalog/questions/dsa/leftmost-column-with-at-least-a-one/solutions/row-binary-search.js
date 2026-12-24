function leftmostColumn(matrix) {
    const [rows, cols] = matrix.dimensions();
    let best = -1;
    let limit = cols;  // only columns left of this one can still beat the best
    for (let row = 0; row < rows; row++) {
        let lo = 0, hi = limit - 1, found = -1;
        while (lo <= hi) {
            const mid = Math.floor((lo + hi) / 2);
            const cell = matrix.get(row, mid);
            if (cell === 1) {
                found = mid;
                hi = mid - 1;
            } else {
                lo = mid + 1;
            }
        }
        if (found !== -1) {
            best = found;
            limit = found;
        }
    }
    return best;
}
