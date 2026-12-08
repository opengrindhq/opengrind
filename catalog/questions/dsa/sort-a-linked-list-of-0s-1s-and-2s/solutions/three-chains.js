function sortListByValue(head) {
    const heads = [null, null, null];
    const tails = [null, null, null];
    let node = head;
    while (node) {
        const following = node.next;
        node.next = null;
        const v = node.val;
        if (!tails[v]) heads[v] = node;
        else tails[v].next = node;
        tails[v] = node;
        node = following;
    }
    let outHead = null;
    let outTail = null;
    for (let v = 0; v < 3; v++) {
        if (!heads[v]) continue;
        if (!outTail) outHead = heads[v];
        else outTail.next = heads[v];
        outTail = tails[v];
    }
    return outHead;
}
