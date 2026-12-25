// Turn every link round, so the last node comes first.
function turnRound(head) {
    let turned = null;
    let node = head;
    while (node !== null) {
        const following = node.next;
        node.next = turned;
        turned = node;
        node = following;
    }
    return turned;
}

function removeNodes(head) {
    // Walk back from the last node. largest is the largest value after node, 0 when there is none.
    let kept = null;
    let largest = 0;
    let node = turnRound(head);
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
