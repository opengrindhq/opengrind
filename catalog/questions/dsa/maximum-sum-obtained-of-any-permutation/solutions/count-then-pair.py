def max_sum_range_query(nums: list[int], requests: list[list[int]]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    # change[i] is how much the count differs from position i - 1 to position i. One extra box past the end.
    change = [0] * (n + 1)
    for start, end in requests:
        past = end + 1  # the first position the request doesn't cover
        change[start] += 1
        change[past] -= 1
    counts = []  # how many requests cover each position
    running = 0
    for i in range(n):
        running += change[i]
        counts.append(running)
    busiest = sorted(counts, reverse=True)  # the same counts, largest first
    values = sorted(nums, reverse=True)
    total = 0
    for i in range(n):
        value = values[i]
        count = busiest[i]
        product = value * count
        total = (total + product) % MOD
    return total
