def full_bloom_flowers(flowers, people):
    return [sum(1 for start, end in flowers if start <= t <= end) for t in people]
