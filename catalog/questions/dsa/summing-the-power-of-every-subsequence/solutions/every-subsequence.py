MOD = 10**9 + 7


def sum_of_power(nums: list[int], k: int) -> int:
    n = len(nums)
    answer = 0
    # Bit i of outer says whether position i is in the subsequence. inner is a group picked from inside it.
    for outer in range(1 << n):
        found = []  # the groups inside outer that add up to k
        inner = outer
        while inner > 0:
            total = sum(nums[i] for i in range(n) if inner >> i & 1)
            if total == k:
                found.append(inner)
            inner = (inner - 1) & outer  # the next group that uses only positions in outer
        power = len(found)
        answer = (answer + power) % MOD
    return answer
