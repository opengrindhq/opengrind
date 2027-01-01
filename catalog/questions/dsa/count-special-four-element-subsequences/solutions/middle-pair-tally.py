def number_of_subsequences(nums: list[int]) -> int:
    n = len(nums)
    left_tally = {}
    total = 0
    for r in range(n):
        # Quotients nums[s] / nums[r] for every s at least two places after r.
        right_tally = {}
        for s in range(r + 2, n):
            quotient = nums[s] / nums[r]
            right_tally[quotient] = right_tally.get(quotient, 0) + 1
        found = 0
        for quotient, times_right in right_tally.items():
            times_left = left_tally.get(quotient, 0)
            found += times_left * times_right
        total += found
        # The next r needs the left picks for q = r - 1 (p at most q - 2) in the tally.
        q = r - 1
        for p in range(q - 1):
            joining = nums[p] / nums[q]
            left_tally[joining] = left_tally.get(joining, 0) + 1
    return total
