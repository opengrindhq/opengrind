def count_interesting_subarrays(nums: list[int], modulo: int, k: int) -> int:
    # Wrong on purpose: asks for exactly k marks, forgetting that k plus modulo marks also pass the test.
    seen = {0: 1}
    count = 0
    answer = 0
    for x in nums:
        mark = 1 if x % modulo == k else 0
        count += mark
        need = count - k
        found = seen.get(need, 0)
        answer += found
        seen[count] = seen.get(count, 0) + 1
    return answer
