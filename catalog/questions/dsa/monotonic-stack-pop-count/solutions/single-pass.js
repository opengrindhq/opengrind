function countPops(strengths) {
    const stack = [];
    let total = 0;
    for (const value of strengths) {
        while (stack.length > 0 && stack[stack.length - 1] <= value) {
            stack.pop();
            total++;
        }
        stack.push(value);
    }
    return total;
}
