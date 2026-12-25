def punishment_number(n):
    total = 0
    for i in range(1, n + 1):
        if can_split(str(i * i), i):
            total += i * i
    return total


def can_split(digits, target):
    def walk(start, running):
        if start == len(digits):
            return running == target
        piece = 0
        for end in range(start, len(digits)):
            piece = piece * 10 + int(digits[end])
            # Once the running total is over the target, later pieces and longer pieces can't bring it back.
            if running + piece > target:
                break
            if walk(end + 1, running + piece):
                return True
        return False

    return walk(0, 0)
