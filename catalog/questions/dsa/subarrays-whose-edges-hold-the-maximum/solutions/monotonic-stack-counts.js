function numberOfSubarrays(nums) {
    let total = 0;
    // Entries are [value, copies]. Values fall from bottom to top.
    const stack = [];
    for (const x of nums) {
        while (stack.length > 0 && stack[stack.length - 1][0] < x) {
            stack.pop();  // x blocks every copy of this value for good
        }
        let pairs = 0;
        const top = stack[stack.length - 1];
        if (top && top[0] === x) {
            pairs = top[1];
            top[1]++;
        } else {
            stack.push([x, 1]);
        }
        const added = pairs + 1;  // one subarray for each earlier copy, and the element alone
        total += added;
    }
    return total;
}
