function splitParts(head, k) {
    let n = 0;
    for (let node = head; node; node = node.next) n++;
    const size = Math.floor(n / k), extra = n % k;
    const parts = [];
    let node = head;
    for (let i = 0; i < k; i++) {
        const length = size + (i < extra ? 1 : 0);
        parts.push(length ? node : null);
        for (let j = 0; j < length - 1; j++) node = node.next;
        if (length) {
            const next = node.next;
            node.next = null;
            node = next;
        }
    }
    return parts;
}
