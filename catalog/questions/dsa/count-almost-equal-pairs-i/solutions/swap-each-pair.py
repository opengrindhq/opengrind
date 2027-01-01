def one_swap(x: int) -> list[int]:
    # Every value one swap of two digits can make from x.
    digits = list(str(x))
    made = []
    for a in range(len(digits) - 1):
        for b in range(a + 1, len(digits)):
            swapped = digits[:]
            swapped[a], swapped[b] = swapped[b], swapped[a]
            made.append(int("".join(swapped)))
    return made


def count_pairs(nums: list[int]) -> int:
    count = 0
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            x, y = nums[i], nums[j]
            from_x = one_swap(x)
            from_y = one_swap(y)
            # One swap on either side is enough; a swap on both sides is not allowed.
            if x == y or y in from_x or x in from_y:
                count += 1
    return count
