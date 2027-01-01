function largestSetSize(first, second) {
    const half = first.length / 2;
    const firstValues = new Set(first);
    const secondValues = new Set(second);
    let shared = 0;
    for (const v of firstValues) {
        if (secondValues.has(v)) shared++;
    }
    const ownFirst = firstValues.size - shared;
    const ownSecond = secondValues.size - shared;
    // A value only one list has can be kept nowhere else, so these fill the places first.
    const keptFirst = Math.min(ownFirst, half);
    const keptSecond = Math.min(ownSecond, half);
    // A shared value can use a leftover place in either list.
    const spare = (half - keptFirst) + (half - keptSecond);
    const keptShared = Math.min(shared, spare);
    return keptFirst + keptSecond + keptShared;
}
