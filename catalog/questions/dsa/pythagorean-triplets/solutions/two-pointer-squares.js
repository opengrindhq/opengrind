function hasPythagoreanTriplet(nums) {
    const squares = nums.map(x => x * x).sort((a, b) => a - b);
    const n = squares.length;
    for (let k = n - 1; k >= 2; k--) {
        const target = squares[k];
        let i = 0, j = k - 1;
        while (i < j) {
            const low = squares[i], high = squares[j];
            const total = low + high;
            if (total === target) return true;
            if (total < target) i++;
            else j--;
        }
    }
    return false;
}
