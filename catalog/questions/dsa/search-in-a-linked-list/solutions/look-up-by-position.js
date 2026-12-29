function searchList(head, k) {
    let length = 0;
    for (let node = head; node; node = node.next) {
        length++;
    }

    for (let position = 0; position < length; position++) {
        let node = head;
        for (let link = 0; link < position; link++) {
            node = node.next;
        }
        if (node.val === k) {
            return 1;
        }
    }
    return 0;
}
