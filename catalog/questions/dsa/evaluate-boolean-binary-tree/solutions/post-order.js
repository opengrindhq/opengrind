function evaluateTree(root) {
    let answer;
    if (root.left === null) {
        // A leaf: its number is its answer.
        answer = root.val === 1;
    } else {
        const left = evaluateTree(root.left);
        const right = evaluateTree(root.right);
        if (root.val === 2) answer = left || right;
        else answer = left && right;
    }
    return answer;
}
