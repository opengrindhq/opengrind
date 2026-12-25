function nextLargerNodes(head) {
    const values = readValues(head);
    const n = values.length;
    const answer = new Array(n).fill(0);
    // Positions still waiting for a larger value. Their values never rise from bottom to top.
    const waiting = [];
    for (let i = 0; i < n; i++) {
        const v = values[i];
        while (waiting.length > 0 && values[waiting[waiting.length - 1]] < v) {
            const j = waiting.pop();
            answer[j] = v;
        }
        waiting.push(i);
    }
    return answer;
}

function readValues(head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    return values;
}
