MOD = 10**9 + 7


def sum_of_good_subsequences(nums: list[int]) -> int:
    good = []  # every good subsequence so far
    answer = 0
    for x in nums:
        # x can follow only a subsequence whose last number is one away from it.
        near = [x - 1, x + 1]
        joined = [seq for seq in good if seq[-1] in near]
        made = [[x]] + [seq + [x] for seq in joined]
        added = sum(sum(seq) for seq in made)
        good = good + made
        answer = (answer + added) % MOD
    return answer
