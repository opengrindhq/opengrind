function lenLongestFibSubseq(arr) {
    const n = arr.length;
    const position = new Map();
    arr.forEach((value, index) => position.set(value, index));
    // length[i][j]: the longest Fibonacci-like chain that ends with arr[i], arr[j], for i < j.
    const length = Array.from({ length: n }, () => new Array(n).fill(2));
    let best = 0;
    for (let j = 0; j < n; j++) {
        for (let i = 0; i < j; i++) {
            const need = arr[j] - arr[i];  // the only value that can come before arr[i], arr[j]
            const k = position.get(need);
            if (k !== undefined && k < i) {
                const before = length[k][i];
                length[i][j] = before + 1;
                best = Math.max(best, length[i][j]);
            }
        }
    }
    return best >= 3 ? best : 0;
}
