function multiplyLists(first, second) {
    const a = [], b = [];
    for (let node = first; node; node = node.next) a.push(node.val);
    for (let node = second; node; node = node.next) b.push(node.val);
    const n = a.length, m = b.length;
    const cells = new Array(n + m).fill(0);
    for (let i = 0; i < n; i++)
        for (let j = 0; j < m; j++)
            cells[(n - 1 - i) + (m - 1 - j)] += a[i] * b[j];
    let carry = 0;
    for (let place = 0; place < n + m; place++) {
        const total = cells[place] + carry;
        cells[place] = total % 10;
        carry = Math.floor(total / 10);
    }
    let top = n + m - 1;
    while (top > 0 && cells[top] === 0) top--;
    let head = null;
    for (let place = 0; place <= top; place++) {
        const node = new ListNode(cells[place]);
        node.next = head;
        head = node;
    }
    return head;
}
