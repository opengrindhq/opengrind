def count_pairs(nums: list[int]) -> int:
    def reachable(x: int) -> set[int]:
        # The number itself (no swap) plus every value one digit swap can make.
        digits = str(x)
        out = {x}
        for i in range(len(digits)):
            for j in range(i + 1, len(digits)):
                swapped = list(digits)
                swapped[i], swapped[j] = swapped[j], swapped[i]
                out.add(int("".join(swapped)))
        return out

    options = [reachable(x) for x in nums]
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            # One swap on either side is enough; a swap on both sides is not allowed.
            if nums[j] in options[i] or nums[i] in options[j]:
                count += 1
    return count
