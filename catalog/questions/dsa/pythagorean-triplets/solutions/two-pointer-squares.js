function hasPythagoreanTriplet(nums) {
    const sq = nums.map(x => x * x).sort((a, b) => a - b);
    const n = sq.length;
    for (let k = n - 1; k >= 2; k--) {
        let i = 0, j = k - 1;
        while (i < j) {
            const s = sq[i] + sq[j];
            if (s === sq[k]) return true;
            if (s < sq[k]) i++;
            else j--;
        }
    }
    return false;
}
