/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function maxSumSubmatrix(matrix, k) {
    const rows = matrix.length, cols = matrix[0].length;
    let found = false, best = 0;
    for (let top = 0; top < rows; top++) {
        const sums = new Array(cols).fill(0);
        for (let bottom = top; bottom < rows; bottom++) {
            for (let c = 0; c < cols; c++) sums[c] += matrix[bottom][c];
            // Earlier running totals, kept sorted. 0 is the start, before any column.
            const prefixes = [0];
            let running = 0;
            for (let right = 0; right < cols; right++) {
                running += sums[right];
                const need = running - k; // a smaller earlier total would leave more than k
                const i = lowerBound(prefixes, need); // the first earlier total that is at least need
                if (i < prefixes.length) {
                    const candidate = running - prefixes[i];
                    if (!found || candidate > best) {
                        best = candidate;
                        found = true;
                    }
                }
                prefixes.splice(lowerBound(prefixes, running), 0, running);
            }
        }
    }
    return best;
}

function lowerBound(arr, target) {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (arr[mid] < target) lo = mid + 1;
        else hi = mid;
    }
    return lo;
}
