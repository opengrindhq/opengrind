function removeOccurrences(head, pattern) {
    const letters = [];
    for (let node = head; node; node = node.next) {
        letters.push(node.val);
    }
    const k = pattern.length;
    const kept = [];
    for (let i = letters.length - 1; i >= 0; i--) {
        const letter = letters[i];
        kept.push(letter);
        // The newest k letters (or all, if fewer), newest first, so they read in list order.
        const start = Math.max(0, kept.length - k);
        const top = kept.slice(start).reverse();
        if (top.length === k && top.every((value, j) => value === pattern[j])) {
            kept.length = start;
        }
    }
    let result = null;
    for (const letter of kept) {
        result = new ListNode(letter, result);
    }
    return result;
}
