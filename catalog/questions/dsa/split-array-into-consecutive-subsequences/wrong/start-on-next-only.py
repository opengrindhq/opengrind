from collections import Counter


def is_possible(nums):
    unused = Counter(nums)
    runs_ending = Counter()
    for x in nums:
        if unused[x] == 0:
            continue
        unused[x] -= 1
        if runs_ending[x - 1] > 0:
            runs_ending[x - 1] -= 1
            runs_ending[x] += 1
        elif unused[x + 1] > 0:  # wrong: a run of two is allowed to start
            unused[x + 1] -= 1
            runs_ending[x + 1] += 1
        else:
            return False
    return True
