function copyRandomList(head) {
    const copies = new Map([[null, null]]);
    for (let n = head; n; n = n.next) copies.set(n, new Node(n.val));
    for (let n = head; n; n = n.next) {
        copies.get(n).next = copies.get(n.next);
        copies.get(n).random = copies.get(n.random);
    }
    return copies.get(head);
}
