function searchList(head, k) {
    for (let node = head; node; node = node.next) {
        if (node.val === k) {
            return 1;
        }
    }
    return 0;
}
