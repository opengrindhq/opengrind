def delete_middle_element(stack: list[int]) -> list[int]:
    # Wrong on purpose: removes the second middle when the count is even.
    mid = len(stack) // 2
    return stack[:mid] + stack[mid + 1:]
