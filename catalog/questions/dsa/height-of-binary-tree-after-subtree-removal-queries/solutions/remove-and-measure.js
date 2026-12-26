function treeQueries(root, queries) {
    const answers = [];
    for (const q of queries) {
        // Start over for every query: walk the tree, skipping the removed subtree.
        let deepest = 0;
        const stack = [[root, 0]];
        while (stack.length > 0) {
            const [node, d] = stack.pop();
            if (node.val === q) continue;
            deepest = Math.max(deepest, d);
            for (const child of [node.left, node.right]) {
                if (child) stack.push([child, d + 1]);
            }
        }
        answers.push(deepest);
    }
    return answers;
}
