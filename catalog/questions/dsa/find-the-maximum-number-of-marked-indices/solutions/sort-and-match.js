function maxNumOfMarkedIndices(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const half = Math.floor(values.length / 2);
    let small = 0;
    for (let big = half; big < values.length; big++) {
        if (small < half && 2 * values[small] <= values[big]) {
            small++;
        }
    }
    return 2 * small;
}
