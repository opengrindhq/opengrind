def sorted_list_to_bst(head: ListNode) -> TreeNode:
    size = 0
    node = head
    while node is not None:
        size += 1
        node = node.next
    cursor = head

    def build(count):
        nonlocal cursor
        if count == 0:
            return None
        left_count = count // 2
        left = build(left_count)
        value = cursor.val
        cursor = cursor.next
        right = build(count - left_count - 1)
        return TreeNode(value, left, right)

    return build(size)
