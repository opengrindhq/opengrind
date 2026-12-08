function thirdMax(nums) {
    const top = [-Infinity, -Infinity, -Infinity];
    for (const x of nums) {
        if (top.includes(x)) continue;
        if (x > top[0]) {
            top[2] = top[1];
            top[1] = top[0];
            top[0] = x;
        } else if (x > top[1]) {
            top[2] = top[1];
            top[1] = x;
        } else if (x > top[2]) {
            top[2] = x;
        }
    }
    return top[2] === -Infinity ? top[0] : top[2];
}
