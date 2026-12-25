function nextLargerNodes(head) {
    const values = readValues(head);
    const n = values.length;
    const answer = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        const v = values[i];
        for (let j = i + 1; j < n; j++) {
            if (values[j] > v) {
                answer[i] = values[j];
                break;
            }
        }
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
