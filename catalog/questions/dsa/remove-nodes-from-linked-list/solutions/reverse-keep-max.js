function removeNodes(head) {
    // Turn every link round, so the walk can start at the last node.
    let turned = null;
    let node = head;
    while (node !== null) {
        const following = node.next;
        node.next = turned;
        turned = node;
        node = following;
    }
    // Walk back from the last node. largest is the largest value after node, 0 when there is none.
    let kept = null;
    let largest = 0;
    node = turned;
    while (node !== null) {
        const following = node.next;
        if (node.val >= largest) {
            largest = node.val;
            // Put the node at the front of the kept list.
            node.next = kept;
            kept = node;
        }
        node = following;
    }
    return kept;
}
