function removeOccurrences(head, pattern) {
    const letters = [];
    for (let node = head; node; node = node.next) {
        letters.push(node.val);
    }
    const k = pattern.length;
    while (true) {
        let found = -1;
        for (let i = letters.length - k; i >= 0; i--) {
            if (pattern.every((value, j) => letters[i + j] === value)) {
                found = i;
                break;
            }
        }
        if (found < 0) break;
        letters.splice(found, k);
    }
    let result = null;
    for (let i = letters.length - 1; i >= 0; i--) {
        result = new ListNode(letters[i], result);
    }
    return result;
}
