def rotate(nums: list[int], k: int) -> None:
    n = len(nums)
    shifted = [0] * n
    for i, value in enumerate(nums):
        shifted[(i + k) % n] = value
    nums[:] = shifted
