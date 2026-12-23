function searchMatrix(matrix, target) {
    for (const row of matrix) {
        let lo = 0, hi = row.length - 1;
        while (lo <= hi) {
            const mid = Math.floor((lo + hi) / 2);
            const value = row[mid];
            if (value === target) return true;
            if (value < target) lo = mid + 1;
            else hi = mid - 1;
        }
    }
    return false;
}
