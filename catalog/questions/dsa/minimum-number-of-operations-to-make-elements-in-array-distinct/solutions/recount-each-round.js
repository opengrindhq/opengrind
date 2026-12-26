function minimumOperations(nums) {
    let steps = 0;
    while (true) {
        const rest = nums.slice(3 * steps);
        const different = new Set(rest);
        if (different.size === rest.length) return steps;
        steps++;
    }
}
