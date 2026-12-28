def special_perm(nums: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums)
    neighbours = [
        [j for j in range(n) if j != i and (nums[i] % nums[j] == 0 or nums[j] % nums[i] == 0)]
        for i in range(n)
    ]
    # ways[mask][last]: orderings of the numbers in mask that end with number `last`.
    ways = [[0] * n for _ in range(1 << n)]
    for i in range(n):
        ways[1 << i][i] = 1
    for mask in range(1, 1 << n):
        for last in range(n):
            count = ways[mask][last]
            if count == 0:
                continue
            for nxt in neighbours[last]:
                if not mask & (1 << nxt):
                    row = ways[mask | (1 << nxt)]
                    row[nxt] = (row[nxt] + count) % MOD
    total = sum(ways[(1 << n) - 1]) % MOD
    return total
