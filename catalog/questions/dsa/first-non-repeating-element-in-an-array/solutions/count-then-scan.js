function firstUnique(nums) {
    const counts = new Map();
    for (const value of nums) {
        const count = (counts.get(value) || 0) + 1;
        counts.set(value, count);
    }
    for (const value of nums) {  // the list again, to keep its order
        const count = counts.get(value);
        if (count === 1) return value;
    }
    return -1;
}
