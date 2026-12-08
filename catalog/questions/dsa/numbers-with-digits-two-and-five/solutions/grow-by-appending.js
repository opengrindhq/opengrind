function digitsTwoFive(limit) {
    const result = [];
    const queue = [2, 5];
    for (let i = 0; i < queue.length; i++) {
        const x = queue[i];
        if (x >= limit) continue;
        result.push(x);
        queue.push(x * 10 + 2, x * 10 + 5);
    }
    return result;
}
