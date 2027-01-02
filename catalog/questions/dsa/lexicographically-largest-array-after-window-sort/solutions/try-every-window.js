function largestAfterWindowSort(order, window) {
    let best = null;
    for (let start = 0; start + window <= order.length; start++) {
        const candidate = order.slice();
        const middle = candidate.slice(start, start + window).sort((x, y) => x - y);
        for (let i = 0; i < window; i++) candidate[start + i] = middle[i];
        // Walk to the first position where the two arrays differ.
        let differs = 0;
        while (best !== null && differs < order.length - 1 && candidate[differs] === best[differs]) differs++;
        if (best === null || candidate[differs] > best[differs]) best = candidate;
    }
    return best;
}
