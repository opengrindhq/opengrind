/**
 * @param {ListNode} head
 * @return {TreeNode}
 */
function sortedListToBst(head) {
    let size = 0;
    for (let node = head; node; node = node.next) {
        size++;
    }
    let cursor = head;

    function build(count) {
        if (count === 0) {
            return null;
        }
        const leftCount = Math.floor(count / 2);
        const rightCount = count - leftCount - 1;
        const left = build(leftCount);
        const value = cursor.val;
        cursor = cursor.next;
        const right = build(rightCount);
        return new TreeNode(value, left, right);
    }

    return build(size);
}
