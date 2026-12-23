function verifyPreorder(preorder) {
    let floor = 0;  // every later number must be bigger than this
    const stack = [];  // numbers whose left side can still grow, smallest on top
    for (const value of preorder) {
        if (value < floor) return false;
        while (stack.length > 0 && stack[stack.length - 1] < value) {
            floor = stack.pop();  // its left side is over
        }
        stack.push(value);
    }
    return true;
}
