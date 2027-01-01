function numberOfPoints(nums) {
    const covered = new Set();
    for (const [start, end] of nums) {
        for (let x = start; x <= end; x++) {
            covered.add(x);
        }
    }
    return covered.size;
}
