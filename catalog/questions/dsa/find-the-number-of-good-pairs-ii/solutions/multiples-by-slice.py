def number_of_pairs(nums1, nums2, k):
    top = max(nums1)
    # count[v] is how many positions of nums1 hold the value v.
    count = [0] * (top + 1)
    for v in nums1:
        count[v] += 1
    total = 0
    answer_for = {}
    for y in nums2:
        t = y * k
        if t > top:
            continue
        if t not in answer_for:
            # Add the slots t, 2t, 3t and so on: the only values t divides.
            answer_for[t] = sum(count[t::t])
        pairs = answer_for[t]
        total += pairs
    return total
