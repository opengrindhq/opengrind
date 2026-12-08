def largest_component_size(nums: list[int]) -> int:
    # Counts how many numbers share each prime, and never links different primes together.
    counts: dict[int, int] = {}
    for num in nums:
        x = num
        primes = set()
        d = 2
        while d * d <= x:
            while x % d == 0:
                primes.add(d)
                x //= d
            d += 1
        if x > 1:
            primes.add(x)
        for p in primes:
            counts[p] = counts.get(p, 0) + 1
    return max(counts.values(), default=1)
