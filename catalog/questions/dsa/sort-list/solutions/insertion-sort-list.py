def sort_list(head):
    dummy = ListNode(0, None)
    node = head
    while node is not None:
        following = node.next
        previous = dummy
        while previous.next is not None and previous.next.val <= node.val:
            previous = previous.next
        node.next = previous.next
        previous.next = node
        node = following
    return dummy.next
