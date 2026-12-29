def min_cost_windows(heights: list[int], k: int) -> list[int]:
    size = max(heights)
    count = [0] * (size + 1)  # Fenwick tree: how many of the window's piles each block holds
    total = [0] * (size + 1)  # Fenwick tree: how many dominoes those piles have
    window_sum = 0
    rank = (k + 1) // 2
    result = []
    for i, entering in enumerate(heights):
        j = entering
        while j <= size:
            count[j] += 1
            total[j] += entering
            j += j & -j
        window_sum += entering
        start = i - k + 1
        if start > 0:
            leaving = heights[start - 1]
            j = leaving
            while j <= size:
                count[j] -= 1
                total[j] -= leaving
                j += j & -j
            window_sum -= leaving
        if start >= 0:
            # Skip every block that ends before the middle pile.
            need = rank
            pos = 0
            for bit in reversed(range(size.bit_length())):
                step = 1 << bit
                nxt = pos + step
                if nxt <= size and count[nxt] < need:
                    pos = nxt
                    need -= count[nxt]
            level = pos + 1
            # Price the piles at or below the level, then the piles above it.
            low_count = low_sum = 0
            j = level
            while j > 0:
                low_count += count[j]
                low_sum += total[j]
                j -= j & -j
            high_count = k - low_count
            high_sum = window_sum - low_sum
            raise_cost = level * low_count - low_sum
            lower_cost = high_sum - level * high_count
            cost = raise_cost + lower_cost
            result.append(cost)
    return result
