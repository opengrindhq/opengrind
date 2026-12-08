def merge_two_lists(list1, list2):
    # Wrong on purpose: puts the list with the smaller head first and hangs the whole other list after it.
    if list1 is None:
        return list2
    if list2 is None:
        return list1
    if list1.val > list2.val:
        list1, list2 = list2, list1
    tail = list1
    while tail.next is not None:
        tail = tail.next
    tail.next = list2
    return list1
