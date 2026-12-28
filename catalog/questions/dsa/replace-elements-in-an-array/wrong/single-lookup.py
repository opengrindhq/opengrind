def array_change(nums, operations):
    # Wrong on purpose: each value is mapped once, so a value replaced again by a later operation is not followed to its final value.
    changed = {}
    for old_value, new_value in operations:
        changed[old_value] = new_value
    result = []
    for i in range(len(nums)):
        value = nums[i]
        final = changed.get(value, value)
        result.append(final)
    return result
