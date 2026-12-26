function multiplyLists(first, second) {
    let a = 0n;
    while (first) {
        a = a * 10n + BigInt(first.val);
        first = first.next;
    }
    let b = 0n;
    while (second) {
        b = b * 10n + BigInt(second.val);
        second = second.next;
    }
    const digits = String(a * b);
    let head = null;
    for (let k = digits.length - 1; k >= 0; k--) {
        const node = new ListNode(Number(digits[k]));
        node.next = head;
        head = node;
    }
    return head;
}
