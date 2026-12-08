def maximum_subarray_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the whole query range is scored, never a shorter piece inside it.
    answer = []
    for lo, hi in queries:
        values = nums[lo:hi + 1]
        while len(values) > 1:
            values = [a ^ b for a, b in zip(values, values[1:])]
        answer.append(values[0])
    return answer
