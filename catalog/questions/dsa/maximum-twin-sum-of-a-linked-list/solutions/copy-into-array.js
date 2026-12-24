/**
 * @param {ListNode} head
 * @return {number}
 */
function pairSum(head) {
    const values = [];
    for (let node = head; node; node = node.next) {
        values.push(node.val);
    }
    const n = values.length;
    let best = 0;
    for (let i = 0; i < n / 2; i++) {
        const j = n - 1 - i; // the twin of index i
        const pair = values[i] + values[j];
        best = Math.max(best, pair);
    }
    return best;
}
