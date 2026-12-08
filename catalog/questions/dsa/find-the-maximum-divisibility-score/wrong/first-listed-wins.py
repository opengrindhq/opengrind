def max_div_score(nums: list[int], divisors: list[int]) -> int:
    # Wrong on purpose: on a tie keeps the divisor listed first, not the smallest.
    best_div, best_score = divisors[0], -1
    for d in divisors:
        score = sum(1 for x in nums if x % d == 0)
        if score > best_score:
            best_div, best_score = d, score
    return best_div
