/**
 * @param {ListNode} head
 * @param {number[]} nums
 * @return {number}
 */
function numComponents(head, nums) {
    const wanted = new Set(nums);
    let components = 0;
    let inRun = false;
    for (let node = head; node !== null; node = node.next) {
        if (wanted.has(node.val)) {
            if (!inRun) components++;
            inRun = true;
        } else {
            inRun = false;
        }
    }
    return components;
}
