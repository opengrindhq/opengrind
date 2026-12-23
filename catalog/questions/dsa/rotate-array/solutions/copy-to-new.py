def rotate(nums: list[int], k: int) -> None:
    n = len(nums)
    shifted = [0] * n
    for i, value in enumerate(nums):
        target = i + k
        place = target % n  # past the end, carry on from the front
        shifted[place] = value
    nums[:] = shifted
