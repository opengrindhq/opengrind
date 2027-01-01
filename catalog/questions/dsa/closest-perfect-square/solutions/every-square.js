function closestSquares(numbers) {
    const result = [];
    for (const n of numbers) {
        let root = 0;
        let square = 0;
        let bestRoot = 0;
        let bestGap = n;
        while (square < n) {
            root++;
            square = root * root;
            const gap = Math.abs(n - square);
            if (gap < bestGap) {
                bestRoot = root;
                bestGap = gap;
            }
        }
        result.push([bestRoot * bestRoot, bestGap]);
    }
    return result;
}
