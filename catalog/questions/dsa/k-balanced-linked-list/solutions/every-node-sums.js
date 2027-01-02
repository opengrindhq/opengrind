function isKBalanced(head, k) {
    const values = [];
    for (let node = head; node; node = node.next) values.push(node.val);
    const n = values.length;
    for (let i = 0; i < n; i++) {
        // values[i] itself is in neither sum.
        let before = 0;
        for (let j = 0; j < i; j++) before += values[j];
        let after = 0;
        for (let j = i + 1; j < n; j++) after += values[j];
        const gap = Math.abs(before - after);
        if (gap > k) return false;
    }
    return true;
}
