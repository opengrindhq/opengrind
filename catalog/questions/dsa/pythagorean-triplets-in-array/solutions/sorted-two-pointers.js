function findTriplets(nums) {
    const vals = [...new Set(nums)].sort((x, y) => x - y);
    const result = [];
    for (let k = 0; k < vals.length; k++) {
        const c2 = vals[k] * vals[k];
        let i = 0, j = k - 1;
        while (i < j) {
            const s = vals[i] * vals[i] + vals[j] * vals[j];
            if (s === c2) {
                result.push([vals[i], vals[j], vals[k]]);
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
