function maxTotal(days, window, costs) {
    let total = 0;
    for (let start = 0; start < days; start++) {
        const end = start + window - 1; // this day's range is start..end
        let pick = start; // position of the costliest seen in the range
        for (let i = start + 1; i <= end; i++) {
            if (costs[i] > costs[pick]) pick = i;
        }
        total += costs[pick];
    }
    return total;
}
