function maximumTotalSum(maximumHeight) {
    const taken = new Set();
    let total = 0;
    for (const cap of maximumHeight) {
        let height = cap;
        while (taken.has(height)) height--;
        if (height < 1) return -1;
        taken.add(height);
        total += height;
    }
    return total;
}
