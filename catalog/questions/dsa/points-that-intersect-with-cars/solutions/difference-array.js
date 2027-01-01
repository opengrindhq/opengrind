function numberOfPoints(nums) {
    const change = new Array(102).fill(0);
    for (const [start, end] of nums) {
        const after = end + 1;
        change[start]++;
        change[after]--;
    }
    let carsOverPoint = 0, covered = 0;
    for (let x = 1; x <= 100; x++) {
        carsOverPoint += change[x];
        if (carsOverPoint > 0) covered++;
    }
    return covered;
}
