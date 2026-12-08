def sort_list(head):
    # Wrong on purpose: when two front values are equal, the merge keeps one node and drops the other.
    def merge(a, b):
        dummy = ListNode(0, None)
        tail = dummy
        while a is not None and b is not None:
            if a.val < b.val:
                tail.next = a
                a = a.next
            elif a.val > b.val:
                tail.next = b
                b = b.next
            else:
                tail.next = a
                a = a.next
                b = b.next
            tail = tail.next
        tail.next = a if a is not None else b
        return dummy.next

    if head is None or head.next is None:
        return head
    slow, fast = head, head.next
    while fast is not None and fast.next is not None:
        slow = slow.next
        fast = fast.next.next
    second = slow.next
    slow.next = None
    return merge(sort_list(head), sort_list(second))
