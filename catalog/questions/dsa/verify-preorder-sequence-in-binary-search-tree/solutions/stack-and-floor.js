function verifyPreorder(preorder) {
    let floor = 0;
    const stack = [];
    for (const value of preorder) {
        if (value < floor) return false;
        while (stack.length > 0 && stack[stack.length - 1] < value) {
            floor = stack.pop();
        }
        stack.push(value);
    }
    return true;
}
