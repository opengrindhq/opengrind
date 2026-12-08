from collections import defaultdict


def count_interesting_subarrays(nums: list[int], modulo: int, k: int) -> int:
    seen = defaultdict(int)  # how many earlier running counts had each remainder
    seen[0] = 1              # the empty start, before the first position
    count = 0                # running count of marked positions, kept mod modulo
    answer = 0
    for x in nums:
        if x % modulo == k:
            count = (count + 1) % modulo
        answer += seen[(count - k) % modulo]
        seen[count] += 1
    return answer
