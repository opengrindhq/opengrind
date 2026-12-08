def sort_list_by_value(head):
    sorted_head = None
    node = head
    while node is not None:
        following = node.next
        if sorted_head is None or node.val < sorted_head.val:
            node.next = sorted_head
            sorted_head = node
        else:
            cur = sorted_head
            while cur.next is not None and cur.next.val <= node.val:
                cur = cur.next
            node.next = cur.next
            cur.next = node
        node = following
    return sorted_head
