function removeOccurrences(head, pattern) {
    const letters = [];
    for (let node = head; node; node = node.next) {
        letters.push(node.val);
    }
    const k = pattern.length;
    const kept = [];
    for (let i = letters.length - 1; i >= 0; i--) {
        kept.push(letters[i]);
        const n = kept.length;
        if (n >= k) {
            let match = true;
            for (let j = 0; j < k && match; j++) {
                if (kept[n - 1 - j] !== pattern[j]) match = false;
            }
            if (match) kept.length = n - k;
        }
    }
    let result = null;
    for (const c of kept) {
        result = new ListNode(c, result);
    }
    return result;
}
