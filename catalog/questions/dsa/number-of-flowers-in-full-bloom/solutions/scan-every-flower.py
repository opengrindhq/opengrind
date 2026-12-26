def full_bloom_flowers(flowers: list[list[int]], people: list[int]) -> list[int]:
    answer = []
    for t in people:
        in_bloom = 0
        for start, end in flowers:
            if start <= t <= end:  # both the first and the last day count
                in_bloom += 1
        answer.append(in_bloom)
    return answer
