MOD = 10 ** 9 + 7


def count_special_subsequences(nums: list[int]) -> int:
    # Each pick is a list of positions. zeros: picks of only 0s; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
    zeros, ones, twos = [], [], []
    for i, x in enumerate(nums):
        if x == 0:
            longer = [pick + [i] for pick in zeros]
            started = [[i]]
            zeros = zeros + longer + started
        elif x == 1:
            longer = [pick + [i] for pick in ones]
            started = [pick + [i] for pick in zeros]
            ones = ones + longer + started
        else:
            longer = [pick + [i] for pick in twos]
            started = [pick + [i] for pick in ones]
            twos = twos + longer + started
    return len(twos) % MOD
