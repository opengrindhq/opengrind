"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _start_and_goal(rng, goal_low, goal_high, start_high):
    start = rng.int(0, start_high)
    goal = rng.int(goal_low, goal_high)
    if goal == start:
        goal = goal_high if start != goal_high else goal_low
    return start, goal


def dense_even_unreachable(rng):
    # 1000 distinct even steps: every value reached stays even, and the odd goal can never be reached.
    nums = rng.sample(range(2, 2001, 2), 1000)
    start = 2 * rng.int(0, 500)
    goal = 2 * rng.int(0, 499) + 1
    return {"nums": nums, "start": start, "goal": goal}


def wide_random(rng):
    # 1000 distinct steps spread across the whole allowed range: most moves leave the 0 to 1000 window at once.
    nums = rng.sample(range(-10**9, 10**9 + 1), 1000)
    start, goal = _start_and_goal(rng, -10**9, 10**9, 1000)
    return {"nums": nums, "start": start, "goal": goal}


def small_dense(rng):
    # 300 distinct small steps: almost every value in the window is one move away from another.
    nums = rng.sample(range(1, 301), 300)
    start, goal = _start_and_goal(rng, 0, 1000, 1000)
    return {"nums": nums, "start": start, "goal": goal}
