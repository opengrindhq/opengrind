function countNodes(head) {
    let count = 0;
    for (let node = head; node; node = node.next) {
        count++;
    }
    return count;
}
