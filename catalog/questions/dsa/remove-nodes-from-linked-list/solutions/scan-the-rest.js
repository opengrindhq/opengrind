function removeNodes(head) {
    // Copy the values into an array, so any of them can be looked at.
    const values = [];
    let node = head;
    while (node !== null) {
        values.push(node.val);
        node = node.next;
    }
    // For each value, find the largest value after it. 0 means there is none.
    const kept = [];
    for (let i = 0; i < values.length; i++) {
        const value = values[i];
        let largestAfter = 0;
        for (let later = i + 1; later < values.length; later++) {
            largestAfter = Math.max(largestAfter, values[later]);
        }
        if (value >= largestAfter) {
            kept.push(value);
        }
    }
    // Build a new list from the kept values.
    const dummy = new ListNode(0);
    let tail = dummy;
    for (const value of kept) {
        tail.next = new ListNode(value);
        tail = tail.next;
    }
    return dummy.next;
}
