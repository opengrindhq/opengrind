/**
 * @param {ListNode} head
 * @return {boolean}
 */
function isPalindrome(head) {
    const values = [];
    let node = head;
    while (node) {
        values.push(node.val);
        node = node.next;
    }
    let left = 0, right = values.length - 1;
    while (left < right) {
        const front = values[left], back = values[right];
        if (front !== back) return false;
        left++;
        right--;
    }
    return true;
}
