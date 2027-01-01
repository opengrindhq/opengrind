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
        ways = [0] * (total + 1)
        for s in range(total + 1):
            # Try every number of copies. The values before this one must make what is left.
            made = 0
            for copies in range(count + 1):
                left = s - copies * value
                if left < 0:
                    break
                made += before[left]
            made %= MOD
            ways[s] = made
    # Each zero can be in or out without changing the sum: zeros + 1 choices.
    answer = sum(ways[l:r + 1]) * (zeros + 1) % MOD
    return answer
