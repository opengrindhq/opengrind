def count_interesting_subarrays(nums: list[int], modulo: int, k: int) -> int:
    answer = 0
    for start in range(len(nums)):
        marks = 0  # marked positions in the part from start to end
        for end in range(start, len(nums)):
            mark = 1 if nums[end] % modulo == k else 0
            marks += mark
            remainder = marks % modulo
            if remainder == k:
                answer += 1
    return answer
