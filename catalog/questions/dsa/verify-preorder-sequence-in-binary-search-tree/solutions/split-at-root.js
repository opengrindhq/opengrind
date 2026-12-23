function verifyPreorder(preorder) {
    // Each job is [start, end, low, high]: the listing from start to end must be a tree whose values sit in (low, high).
    const jobs = [[0, preorder.length, 0, Infinity]];
    while (jobs.length > 0) {
        const [start, end, low, high] = jobs.pop();
        if (start >= end) continue;
        const root = preorder[start];
        if (root <= low || root >= high) return false;
        let split = start + 1;
        while (split < end && preorder[split] < root) split++;
        for (let k = start + 1; k < split; k++) {
            if (preorder[k] <= low || preorder[k] >= root) return false;
        }
        for (let k = split; k < end; k++) {
            if (preorder[k] <= root || preorder[k] >= high) return false;
        }
        jobs.push([start + 1, split, low, root]);
        jobs.push([split, end, root, high]);
    }
    return true;
}
