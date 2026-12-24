function addHalves(head) {
    const digits = [];
    for (let node = head; node; node = node.next) digits.push(node.val);
    const n = digits.length;
    const split = Math.floor((n + 1) / 2);
    let i = split - 1, j = n - 1, carry = 0;
    const out = [];
    while (i >= 0 || j >= split || carry) {
        let first = 0, second = 0;
        if (i >= 0) first = digits[i--];
        if (j >= split) second = digits[j--];
        const total = first + second + carry;
        const digit = total % 10;
        out.push(digit);
        carry = Math.floor(total / 10);
    }
    while (out.length > 1 && out[out.length - 1] === 0) out.pop();
    if (out.length === 0) out.push(0);
    let result = null;
    for (const digit of out) result = new ListNode(digit, result);
    return result;
}
