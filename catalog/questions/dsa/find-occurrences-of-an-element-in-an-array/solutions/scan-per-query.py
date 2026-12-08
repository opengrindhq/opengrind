def occurrences_of_element(nums: list[int], queries: list[int], x: int) -> list[int]:
    answer = []
    for q in queries:
        seen = 0
        found = -1
        for i, value in enumerate(nums):
            if value == x:
                seen += 1
                if seen == q:
                    found = i
                    break
        answer.append(found)
    return answer
