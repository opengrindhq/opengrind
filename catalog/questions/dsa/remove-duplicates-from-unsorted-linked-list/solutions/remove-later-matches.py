def remove_duplicates(head):
    cur = head
    while cur:
        prev = cur
        run = cur.next
        while run:
            if run.val == cur.val:
                prev.next = run.next
            else:
                prev = run
            run = run.next
        cur = cur.next
    return head
