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
        right_count = count - left_count - 1
        left = build(left_count)
        value = cursor.val
        cursor = cursor.next
        right = build(right_count)
        return TreeNode(value, left, right)

    return build(size)
