function maxShipments(weight) {
    const stack = []; // positions that can still be the nearest heavier one; the lightest is on top
    let lastEnd = -1; // where the last taken shipment ends
    let count = 0;
    for (let r = 0; r < weight.length; r++) {
        const w = weight[r];
        while (stack.length && weight[stack[stack.length - 1]] <= w) stack.pop();
        const start = stack.length ? stack[stack.length - 1] : -1; // the nearest heavier position before r
        if (start > lastEnd) {
            count++;
            lastEnd = r;
        }
        stack.push(r);
    }
    return count;
}
