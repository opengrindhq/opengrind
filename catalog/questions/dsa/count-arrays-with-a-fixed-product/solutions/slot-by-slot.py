MOD = 10**9 + 7


def ways_to_fill_array(queries: list[list[int]]) -> list[int]:
    answers = []
    for n, k in queries:
        divisors = [d for d in range(1, k + 1) if k % d == 0]
        counts = {d: 1 for d in divisors}  # one slot: it must hold the product itself
        for slots in range(2, n + 1):
            new_counts = {}
            for product in divisors:
                # For each number the newest slot can hold, what the other slots must multiply to.
                lefts = [product // last for last in divisors if product % last == 0]
                total = sum(counts[left] for left in lefts) % MOD
                new_counts[product] = total
            counts = new_counts
        answers.append(counts[k])
    return answers
