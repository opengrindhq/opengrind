function getSneakyNumbers(nums) {
    const seen = new Set();
    const sneaky = [];
    for (const value of nums) {
        if (seen.has(value)) {
            sneaky.push(value);
        } else {
            seen.add(value);
        }
    }
    return sneaky;
}
