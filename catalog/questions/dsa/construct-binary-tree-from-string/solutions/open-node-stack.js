function treeFromString(s) {
    let root = null;
    // Each open node, with how many of its child slots are already used (an empty pair counts as one).
    const stack = [];
    let i = 0;
    const n = s.length;
    while (i < n) {
        const c = s[i];
        if (c === "(") {
            if (i + 1 < n && s[i + 1] === ")") {
                stack[stack.length - 1][1] += 1;
                i += 2;
            } else {
                i += 1;
            }
        } else if (c === ")") {
            stack.pop();
            i += 1;
        } else {
            let j = c === "-" ? i + 1 : i;
            while (j < n && s[j] >= "0" && s[j] <= "9") j++;
            const node = new TreeNode(Number(s.slice(i, j)), null, null);
            if (stack.length === 0) {
                root = node;
            } else {
                const parent = stack[stack.length - 1];
                if (parent[1] === 0) parent[0].left = node;
                else parent[0].right = node;
                parent[1] += 1;
            }
            stack.push([node, 0]);
            i = j;
        }
    }
    return root;
}
