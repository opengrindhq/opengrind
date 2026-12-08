function numberOfSubarrays(nums) {
    let total = 0;
    // Entries are [value, copies], with values falling from bottom to top.
    const stack = [];
    for (const x of nums) {
        while (stack.length > 0 && stack[stack.length - 1][0] < x) {
            stack.pop();
        }
        const top = stack[stack.length - 1];
        if (top && top[0] === x) {
            total += top[1];
            top[1]++;
        } else {
            stack.push([x, 1]);
        }
        total++;
    }
    return total;
}
