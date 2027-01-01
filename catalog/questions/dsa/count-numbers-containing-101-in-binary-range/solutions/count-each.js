function countPatternMatches(low, high) {
    let total = 0;
    for (let x = low; x <= high; x++) {
        const text = x.toString(2);
        if (text.includes('101')) total++;
    }
    return total;
}
