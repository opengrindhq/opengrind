function largestSetSize(first, second) {
    const half = first.length / 2;
    const firstValues = new Set(first);
    const secondValues = new Set(second);
    let shared = 0;
    for (const v of firstValues) {
        if (secondValues.has(v)) shared++;
    }
    const onlyFirst = Math.min(firstValues.size - shared, half);
    const onlySecond = Math.min(secondValues.size - shared, half);
    const spare = (half - onlyFirst) + (half - onlySecond);
    return onlyFirst + onlySecond + Math.min(shared, spare);
}
