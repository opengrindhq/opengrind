def max_mountain_sum(max_heights: list[int]) -> int:
    # Wrong on purpose: caps every tower at the peak's height, forgetting that heights must keep stepping toward the peak.
    return max(sum(min(h, peak) for h in max_heights) for peak in max_heights)
