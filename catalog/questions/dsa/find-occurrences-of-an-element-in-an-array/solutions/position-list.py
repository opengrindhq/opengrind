def occurrences_of_element(nums: list[int], queries: list[int], x: int) -> list[int]:
    positions = []
    for i, value in enumerate(nums):
        if value == x:
            positions.append(i)
    count = len(positions)
    answer = []
    for q in queries:
        entry = q - 1
        found = positions[entry] if q <= count else -1
        answer.append(found)
    return answer
