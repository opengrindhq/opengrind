def delete_middle_element(stack: list[int]) -> list[int]:
    mid = (len(stack) - 1) // 2
    return stack[:mid] + stack[mid + 1:]
