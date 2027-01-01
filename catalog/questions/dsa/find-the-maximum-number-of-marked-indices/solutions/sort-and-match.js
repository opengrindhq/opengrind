function maxNumOfMarkedIndices(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const half = Math.floor(values.length / 2);
    let small = 0;
    for (let big = half; big < values.length; big++) {
        const waiting = values[small];
        const partner = values[big];
        const need = 2 * waiting;
        if (small < half && need <= partner) {
            small++;
        }
    }
    return 2 * small;
}
