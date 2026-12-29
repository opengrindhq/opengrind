function findTriplets(nums) {
    const vals = [...new Set(nums)].sort((x, y) => x - y);
    const squares = vals.map((v) => v * v);
    const result = [];
    for (let k = 0; k < vals.length; k++) {
        const c = vals[k], c2 = squares[k];
        let i = 0, j = k - 1;
        while (i < j) {
            const a = vals[i], b = vals[j];
            const s = squares[i] + squares[j];
            if (s === c2) {
                result.push([a, b, c]);
                i++;
                j--;
            } else if (s < c2) {
                i++;
            } else {
                j--;
            }
        }
    }
    return result;
}
