from math import gcd


def minimum_increments(nums, target):
    best = [float("inf")]
    goal = [1] * len(nums)  # goal[i]: what nums[i] has to be a multiple of, so far

    def place(done, moves):
        if done == len(target):
            best[0] = min(best[0], moves)
            return
        for i, value in enumerate(nums):
            before = goal[i]
            # The smallest number that is a multiple of everything nums[i] has to serve.
            shared = before * target[done] // gcd(before, target[done])
            extra = (-value) % shared - (-value) % before
            reached = moves + extra
            goal[i] = shared
            place(done + 1, reached)
            goal[i] = before

    place(0, 0)
    return best[0]
