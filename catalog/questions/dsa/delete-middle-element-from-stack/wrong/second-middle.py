def delete_middle_element(stack: list[int]) -> list[int]:
    # Wrong on purpose: removes the second middle when the count is even.
    mid = len(stack) // 2
    result = []
    for i in range(len(stack)):
        if i != mid:
            result.append(stack[i])
    return result
