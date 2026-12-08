function nextLargerNodes(head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    const answer = new Array(values.length).fill(0);
    // Positions still waiting for a larger value. Their values get smaller from the bottom up.
    const waiting = [];
    for (let i = 0; i < values.length; i++) {
        while (waiting.length > 0 && values[waiting[waiting.length - 1]] < values[i]) {
            answer[waiting.pop()] = values[i];
        }
        waiting.push(i);
    }
    return answer;
}
