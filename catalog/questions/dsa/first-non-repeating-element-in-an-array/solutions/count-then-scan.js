function firstUnique(nums) {
    const counts = new Map();
    for (const x of nums) counts.set(x, (counts.get(x) || 0) + 1);
    for (const x of nums) {
        if (counts.get(x) === 1) return x;
    }
    return -1;
}
