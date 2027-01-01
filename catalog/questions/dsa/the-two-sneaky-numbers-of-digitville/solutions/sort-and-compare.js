function getSneakyNumbers(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const sneaky = [];
    for (let i = 1; i < ordered.length; i++) {
        const before = ordered[i - 1];
        const value = ordered[i];
        if (value === before) {
            sneaky.push(value);
        }
    }
    return sneaky;
}
