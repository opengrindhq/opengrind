function dominantGrade(grades) {
    let high = 0;
    let minHigh = 'Z', minLow = 'Z', minAll = 'Z';
    for (const g of grades) {
        if (g < minAll) minAll = g;
        if (g <= 'C') {
            high++;
            if (g < minHigh) minHigh = g;
        } else if (g < minLow) {
            minLow = g;
        }
    }
    const low = grades.length - high;
    if (high > low) return minHigh;
    if (low > high) return minLow;
    return minAll;
}
