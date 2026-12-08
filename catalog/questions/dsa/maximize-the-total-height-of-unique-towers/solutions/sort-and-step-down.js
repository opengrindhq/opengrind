function maximumTotalSum(maximumHeight) {
    const caps = [...maximumHeight].sort((a, b) => b - a);
    let total = 0;
    let ceiling = Infinity;
    for (const cap of caps) {
        const height = Math.min(cap, ceiling - 1);
        if (height < 1) return -1;
        total += height;
        ceiling = height;
    }
    return total;
}
