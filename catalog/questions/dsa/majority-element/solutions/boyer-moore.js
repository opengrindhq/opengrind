function majorityElement(nums) {
    let candidate = null;
    let count = 0;
    for (const value of nums) {
        if (count === 0) candidate = value;
        count += value === candidate ? 1 : -1;
    }
    return candidate;
}
