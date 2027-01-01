def count_interesting_subarrays(nums: list[int], modulo: int, k: int) -> int:
    seen = {0: 1}  # how many times each running count has come up; the empty start counts once
    count = 0      # marked positions so far, kept mod modulo
    answer = 0
    for x in nums:
        mark = 1 if x % modulo == k else 0
        count = (count + mark) % modulo
        need = (count - k) % modulo  # the count just before a part that ends here and passes
        found = seen.get(need, 0)
        answer += found
        seen[count] = seen.get(count, 0) + 1
    return answer
