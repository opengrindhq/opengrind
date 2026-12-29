function splitAlternating(head) {
    const first = [], second = [];
    let node = head;
    let place = 1;
    while (node) {
        if (place % 2 === 1) first.push(node);
        else second.push(node);
        node = node.next;
        place++;
    }
    for (const row of [first, second]) {
        for (let i = 0; i + 1 < row.length; i++) row[i].next = row[i + 1];
        if (row.length > 0) row[row.length - 1].next = null;
    }
    return [first.length > 0 ? first[0] : null, second.length > 0 ? second[0] : null];
}
