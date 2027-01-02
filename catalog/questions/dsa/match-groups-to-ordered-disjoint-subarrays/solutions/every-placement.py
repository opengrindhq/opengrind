import sys


def can_choose(groups: list[list[int]], nums: list[int]) -> bool:
    # One call for each group; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), len(groups) + 100))

    def fits(wanted, start):
        for t in range(len(wanted)):
            if nums[start + t] != wanted[t]:
                return False
        return True

    def place(g, pos):
        # Can group g and every group after it be placed from index pos on?
        if g == len(groups):
            return True
        group = groups[g]
        for start in range(pos, len(nums) - len(group) + 1):
            if fits(group, start):
                after = start + len(group)  # where the next group may begin
                if place(g + 1, after):
                    return True
        return False

    result = place(0, 0)
    return result
