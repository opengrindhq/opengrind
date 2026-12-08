function maximumEvenSplit(finalSum) {
    if (finalSum % 2 !== 0) return [];
    const parts = [];
    let even = 2, remaining = finalSum;
    // Take the next even number while the rest stays bigger than it; the last part takes whatever is left.
    while (remaining > 2 * even) {
        parts.push(even);
        remaining -= even;
        even += 2;
    }
    parts.push(remaining);
    return parts;
}
