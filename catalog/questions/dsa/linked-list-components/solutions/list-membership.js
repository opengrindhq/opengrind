/**
 * @param {ListNode} head
 * @param {number[]} nums
 * @return {number}
 */
function numComponents(head, nums) {
    let components = 0;
    let inRun = false;
    for (let node = head; node !== null; node = node.next) {
        if (nums.includes(node.val)) {
            if (!inRun) components++;
            inRun = true;
        } else {
            inRun = false;
        }
    }
    return components;
}
