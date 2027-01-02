def maximum_strength(nums: list[int], k: int) -> int:
    NEG = float("-inf")
    # finished[j]: the best total of j subarrays that have all ended.
    # still_open[j]: the best total when subarray j includes the current element.
    finished = [NEG] * (k + 1)
    still_open = [NEG] * (k + 1)
    finished[0] = 0
    for i, x in enumerate(nums):
        # From k down to 1, so finished[j - 1] has not seen x yet.
        for j in range(k, 0, -1):
            weight = k - j + 1 if j % 2 == 1 else -(k - j + 1)
            push = weight * x
            extend = still_open[j]
            begin = finished[j - 1]
            start = extend if extend > begin else begin
            if start > NEG:
                still_open[j] = start + push
            leave_out = finished[j]
            if still_open[j] > leave_out:
                finished[j] = still_open[j]
    return finished[k]
