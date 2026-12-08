def array_change(nums, operations):
    # Wrong on purpose: each value is mapped once, so a value replaced again by a later operation is not followed to its final value.
    changed = {}
    for old, new in operations:
        changed[old] = new
    return [changed.get(x, x) for x in nums]
