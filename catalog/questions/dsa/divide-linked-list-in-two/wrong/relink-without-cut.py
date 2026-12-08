def split_alternating(head):
    # Wrong on purpose: relinks the alternate nodes but never cuts the end of the first list.
    odd_head = head
    even_head = head.next if head else None
    odd, even = odd_head, even_head
    while even and even.next:
        odd.next = even.next
        odd = odd.next
        even.next = odd.next
        even = even.next
    return [odd_head, even_head]
