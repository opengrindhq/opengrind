def minimum_cost(s: str) -> int:
    n = len(s)
    total = 0
    for i in range(n - 1):
        left_cost = i + 1  # flip 0..i
        right_from = i + 1
        right_cost = n - right_from  # flip right_from..n-1
        paid = min(left_cost, right_cost) if s[i] != s[right_from] else 0
        total += paid
    return total
