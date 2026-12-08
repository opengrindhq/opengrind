function maxShipments(weight) {
    const stack = [];
    let lastEnd = -1, count = 0;
    for (let r = 0; r < weight.length; r++) {
        while (stack.length && weight[stack[stack.length - 1]] <= weight[r]) stack.pop();
        if (stack.length && stack[stack.length - 1] > lastEnd) {
            count++;
            lastEnd = r;
        }
        stack.push(r);
    }
    return count;
}
