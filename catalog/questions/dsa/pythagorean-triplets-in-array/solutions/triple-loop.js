function findTriplets(nums) {
    const vals = [...new Set(nums)].sort((x, y) => x - y);
    const squares = vals.map((v) => v * v);
    const result = [];
    for (let k = 0; k < vals.length; k++) {
        const c = vals[k], c2 = squares[k];
        for (let i = 0; i < k; i++) {
            for (let j = i + 1; j < k; j++) {
                if (squares[i] + squares[j] === c2) {
                    result.push([vals[i], vals[j], c]);
                }
            }
        }
    }
    return result;
}
