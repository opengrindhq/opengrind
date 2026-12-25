def delete_middle_element(stack: list[int]) -> list[int]:
    mid = (len(stack) - 1) // 2
    result = []
    for i in range(len(stack)):
        if i != mid:
            result.append(stack[i])
    return result
