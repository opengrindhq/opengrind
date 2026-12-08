def max_div_score(nums: list[int], divisors: list[int]) -> int:
    best_div, best_score = -1, -1
    for d in divisors:
        score = sum(1 for x in nums if x % d == 0)
        # A higher score wins; on a tie the smaller divisor wins.
        if score > best_score or (score == best_score and d < best_div):
            best_div, best_score = d, score
    return best_div
