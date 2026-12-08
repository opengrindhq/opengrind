function numberOfPoints(nums) {
    const change = new Array(102).fill(0);
    for (const [start, end] of nums) {
        change[start]++;
        change[end + 1]--;
    }
    let covered = 0, carsOverPoint = 0;
    for (let x = 1; x <= 100; x++) {
        carsOverPoint += change[x];
        if (carsOverPoint > 0) covered++;
    }
    return covered;
}
