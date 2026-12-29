def max_happy_groups(batch_size, groups):
    b = batch_size
    left = [0] * b
    for g in groups:
        over = g % b
        left[over] += 1
    # Groups that fill whole batches are happy when served first, and they leave the next batch fresh.
    happy = left[0]
    left[0] = 0
    memo = {}

    def best(left, served):
        # `left` holds how many groups of each remainder are still to serve; `served` is the donuts already gone from the open batch.
        # The counts alone fix `served`, so they are a complete key.
        key = 0
        for s in range(b):
            key = key * 31 + left[s]
        if key in memo:
            return memo[key]
        result = 0
        for size in range(1, b):
            if left[size]:
                rest = left[:]
                rest[size] -= 1
                gain = 1 if served == 0 else 0
                after = (served + size) % b
                ahead = best(rest, after)
                total = gain + ahead
                result = max(result, total)
        memo[key] = result
        return result

    answer = happy + best(left, 0)
    return answer
