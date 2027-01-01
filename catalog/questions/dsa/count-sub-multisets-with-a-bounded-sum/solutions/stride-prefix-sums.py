from collections import Counter

MOD = 10**9 + 7


def count_sub_multisets(nums: list[int], l: int, r: int) -> int:
    counts = Counter(nums)
    zeros = counts.pop(0, 0)
    total = sum(nums)
    # With no values there is one way to make 0, the empty sub-multiset, and no way to make anything else.
    no_values = [1] + [0] * total
    # ways[s] counts the sub-multisets of the values handled so far whose sum is s.
    ways = no_values
    for value, count in counts.items():
        before = ways
        # running[s] adds before[s], before[s - value], before[s - 2 * value], and so on.
        running = [0] * (total + 1)
        ways = [0] * (total + 1)
        step = (count + 1) * value
        for s in range(total + 1):
            near = s - value
            sofar = (before[s] + (running[near] if near >= 0 else 0)) % MOD
            running[s] = sofar
            # The boxes from s - step back would need more than count copies, so take them off.
            far = s - step
            extra = running[far] if far >= 0 else 0
            made = (sofar - extra) % MOD
            ways[s] = made
    # Each zero can be in or out without changing the sum: zeros + 1 choices.
    answer = sum(ways[l:r + 1]) * (zeros + 1) % MOD
    return answer
