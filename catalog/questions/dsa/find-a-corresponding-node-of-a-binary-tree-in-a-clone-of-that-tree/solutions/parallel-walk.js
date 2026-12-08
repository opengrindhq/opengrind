function getTargetCopy(original, cloned, target) {
    const stack = [[original, cloned]];
    while (stack.length > 0) {
        const [a, b] = stack.pop();
        if (a === null) continue;
        if (a === target) return b;
        stack.push([a.left, b.left]);
        stack.push([a.right, b.right]);
    }
    return null;
}
