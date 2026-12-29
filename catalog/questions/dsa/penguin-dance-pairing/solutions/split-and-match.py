def max_dance_pairs(males: list[int], females: list[int]) -> int:
    def count_pairs(small: list[int], big: list[int]) -> int:
        # Both lists are sorted. p is the shortest one still waiting in small.
        p = 0
        for tall in big:
            if p < len(small):
                shortest = small[p]
                if shortest < tall:
                    p += 1
        return p

    male_taller, male_shorter = [], []
    female_taller, female_shorter = [], []
    for m in males:
        if m > 0:
            male_taller.append(m)
        else:
            male_shorter.append(-m)
    for f in females:
        if f > 0:
            female_taller.append(f)
        else:
            female_shorter.append(-f)

    male_taller.sort()
    male_shorter.sort()
    female_taller.sort()
    female_shorter.sort()
    return count_pairs(male_taller, female_shorter) + count_pairs(female_taller, male_shorter)
