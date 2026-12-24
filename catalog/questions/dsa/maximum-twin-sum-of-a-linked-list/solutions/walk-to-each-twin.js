/**
 * @param {ListNode} head
 * @return {number}
 */
function pairSum(head) {
    let n = 0;
    for (let node = head; node; node = node.next) {
        n++;
    }

    function valueAt(k) {
        let node = head;
        for (let step = 0; step < k; step++) {
            node = node.next;
        }
        return node.val;
    }

    let best = 0;
    for (let i = 0; i < n / 2; i++) {
        const j = n - 1 - i; // the twin of node i
        const pair = valueAt(i) + valueAt(j); // two walks, both from the head
        best = Math.max(best, pair);
    }
    return best;
}
