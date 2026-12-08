def num_components(head, nums):
    # Wrong on purpose: once a run starts, the flag is never cleared, so later runs are missed.
    wanted = set(nums)
    components = 0
    in_run = False
    node = head
    while node is not None:
        if node.val in wanted and not in_run:
            components += 1
            in_run = True
        node = node.next
    return components
