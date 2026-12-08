function addHalves(head) {
    const digits = [];
    for (let node = head; node; node = node.next) digits.push(node.val);
    const n = digits.length;
    const first = Math.floor((n + 1) / 2);
    let i = first - 1, j = n - 1, carry = 0;
    const out = [];
    while (i >= 0 || j >= first || carry) {
        let total = carry;
        if (i >= 0) total += digits[i--];
        if (j >= first) total += digits[j--];
        out.push(total % 10);
        carry = Math.floor(total / 10);
    }
    while (out.length > 1 && out[out.length - 1] === 0) out.pop();
    if (out.length === 0) out.push(0);
    let result = null;
    for (const d of out) result = new ListNode(d, result);
    return result;
}
