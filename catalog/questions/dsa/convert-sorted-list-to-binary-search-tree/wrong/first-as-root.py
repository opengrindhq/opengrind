def sorted_list_to_bst(head: ListNode) -> TreeNode:
    # Wrong on purpose: the first value becomes the root and every later value hangs on the right.
    if head is None:
        return None
    root = TreeNode(head.val, None, None)
    current = root
    node = head.next
    while node is not None:
        current.right = TreeNode(node.val, None, None)
        current = current.right
        node = node.next
    return root
