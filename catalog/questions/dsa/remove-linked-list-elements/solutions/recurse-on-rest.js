function removeElements(head, val) {
    if (head === null) return null;
    const rest = removeElements(head.next, val);
    head.next = rest;
    const result = head.val === val ? rest : head;
    return result;
}
