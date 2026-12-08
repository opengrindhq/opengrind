def max_k_divisible_components(n, edges, values, k):
    # Wrong on purpose: counts nodes that are divisible by k on their own, and ignores what each one holds with its subtree.
    return max(1, sum(1 for v in values if v % k == 0))
