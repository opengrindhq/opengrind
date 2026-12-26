function minimalKSum(nums, k) {
    const listed = new Set(nums);
    let total = 0;
    let candidate = 1;
    while (k > 0) {
        if (!listed.has(candidate)) {
            total += candidate;
            k--;
        }
        candidate++;
    }
    return total;
}
