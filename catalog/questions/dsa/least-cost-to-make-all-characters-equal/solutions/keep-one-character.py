def minimum_cost(s: str) -> int:
    n = len(s)
    least = n * n  # more than any choice can cost
    for keep in range(n):
        paid = []
        for i in range(n - 1):
            if s[i] == s[i + 1]:
                paid.append(0)
            elif i < keep:
                paid.append(i + 1)  # flip 0..i
            else:
                paid.append(n - i - 1)  # flip i+1..n-1
        cost = sum(paid)
        least = min(least, cost)
    return least
