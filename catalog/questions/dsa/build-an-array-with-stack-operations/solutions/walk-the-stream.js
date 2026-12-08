function buildArray(target, n) {
    // n is not needed: reading stops at the last target value.
    const ops = [];
    let want = 0;
    for (let x = 1; x <= target[target.length - 1]; x++) {
        ops.push("Push");
        if (x === target[want]) {
            want++;
        } else {
            ops.push("Pop");
        }
    }
    return ops;
}
