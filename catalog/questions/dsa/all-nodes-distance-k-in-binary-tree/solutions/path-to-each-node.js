function distanceK(root, target, k) {
    function rootPath(goal) {
        const path = [];

        function walk(node) {
            if (!node) return false;
            path.push(node);
            if (node === goal || walk(node.left) || walk(node.right)) return true;
            path.pop();
            return false;
        }

        walk(root);
        return path;
    }

    const targetPath = rootPath(target);
    const answer = [];
    const stack = [root];
    while (stack.length) {
        const node = stack.pop();
        const path = rootPath(node);
        let shared = 0;
        while (shared < path.length && shared < targetPath.length
               && path[shared] === targetPath[shared]) {
            shared++;
        }
        // The paths split after their last shared node, path[shared - 1].
        const up = targetPath.length - shared;  // edges from target up to that node
        const down = path.length - shared;      // edges from there down to node
        const distance = up + down;
        if (distance === k) answer.push(node.val);
        for (const child of [node.left, node.right]) {
            if (child) stack.push(child);
        }
    }
    return answer;
}
