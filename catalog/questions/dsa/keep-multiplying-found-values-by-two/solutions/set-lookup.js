function findFinalValue(nums, original) {
    const present = new Set(nums);
    while (present.has(original)) {
        original *= 2;
    }
    return original;
}
