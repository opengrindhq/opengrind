function sumOfThree(num) {
    for (let start = -1; start < num; start++) {
        const total = start + (start + 1) + (start + 2);
        if (total === num) return [start, start + 1, start + 2];
        if (total > num) return [];
    }
    return [];
}
