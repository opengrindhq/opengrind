def sorted_list_to_bst(head: ListNode) -> TreeNode:
    def build(start, stop):
        # Build from the list nodes from start up to, but not including, stop.
        if start is stop:
            return None
        slow, fast = start, start
        while fast is not stop and fast.next is not stop:
            slow = slow.next
            fast = fast.next.next
        return TreeNode(slow.val, build(start, slow), build(slow.next, stop))

    return build(head, None)
