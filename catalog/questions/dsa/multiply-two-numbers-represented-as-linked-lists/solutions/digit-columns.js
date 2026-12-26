function multiplyLists(first, second) {
    const a = [], b = [];
    for (let node = first; node; node = node.next) a.push(node.val);
    for (let node = second; node; node = node.next) b.push(node.val);
    const n = a.length, m = b.length;
    const columns = new Array(n + m).fill(0);
    for (let i = 0; i < n; i++)
        for (let j = 0; j < m; j++) {
            const p = n - 1 - i, q = m - 1 - j;
            const place = p + q;
            const product = a[i] * b[j];
            columns[place] += product;
        }
    const digits = new Array(n + m).fill(0);
    let carry = 0;
    for (let k = 0; k < n + m; k++) {
        const total = columns[k] + carry;
        digits[k] = total % 10;
        carry = Math.floor(total / 10);
    }
    let top = n + m - 1;
    while (top > 0 && digits[top] === 0) top--;
    let head = null;
    for (let k = 0; k <= top; k++) {
        const node = new ListNode(digits[k]);
        node.next = head;
        head = node;
    }
    return head;
}
