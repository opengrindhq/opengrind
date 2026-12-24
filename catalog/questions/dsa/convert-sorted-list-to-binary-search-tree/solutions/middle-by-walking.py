def sorted_list_to_bst(head: ListNode) -> TreeNode:
    def build(start, stop):
        # Build from the list nodes from start up to, but not including, stop.
        if start is stop:
            return None
        slow, fast = start, start
        while fast is not stop and fast.next is not stop:
            slow = slow.next
            fast = fast.next.next
        middle = slow
        left = build(start, middle)
        right = build(middle.next, stop)
        return TreeNode(middle.val, left, right)

    return build(head, None)
