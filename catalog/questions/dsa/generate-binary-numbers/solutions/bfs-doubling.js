function generateBinaryNumbers(n) {
    const result = [];
    const queue = [1];
    let head = 0;
    while (head < queue.length) {
        const x = queue[head++];
        if (x > n) break;
        result.push(x.toString(2));
        queue.push(2 * x, 2 * x + 1);
    }
    return result;
}
