def max_happy_groups(batch_size, groups):
    b = batch_size
    left = [0] * b
    for g in groups:
        left[g % b] += 1
    # Groups that fill whole batches are happy wherever they start, and they leave the batch unchanged.
    happy = left[0]
    left[0] = 0
    memo = {}

    def best(served):
        # `left` holds how many groups of each remainder are still to serve; `served` is the donuts given so far, mod batch_size.
        # The counts alone fix `served`, so they are a complete key.
        key = 0
        for s in range(b):
            key = key * 31 + left[s]
        if key in memo:
            return memo[key]
        result = 0
        for size in range(1, b):
            if left[size]:
                left[size] -= 1
                gain = 1 if served == 0 else 0
                result = max(result, gain + best((served + size) % b))
                left[size] += 1
        memo[key] = result
        return result

    return happy + best(0)
