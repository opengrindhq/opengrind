from collections import defaultdict


def count_interesting_subarrays(nums: list[int], modulo: int, k: int) -> int:
    # Wrong on purpose: asks for exactly k marks, forgetting that k plus modulo marks also pass the test.
    seen = defaultdict(int)
    seen[0] = 1
    count = 0
    answer = 0
    for x in nums:
        if x % modulo == k:
            count += 1
        answer += seen[count - k]
        seen[count] += 1
    return answer
