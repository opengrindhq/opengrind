function maxTotal(days, window, costs) {
    const best = [];
    let head = 0;
    let total = 0;
    for (let i = 0; i < costs.length; i++) {
        while (best.length > head && costs[best[best.length - 1]] <= costs[i]) best.pop();
        best.push(i);
        if (best[head] <= i - window) head++;
        if (i >= window - 1) total += costs[best[head]];
    }
    return total;
}
