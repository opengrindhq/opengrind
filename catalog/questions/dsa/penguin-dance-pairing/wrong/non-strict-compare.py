def max_dance_pairs(males: list[int], females: list[int]) -> int:
    # Wrong on purpose: counts equal heights as meeting a strict wish.
    def pairs(small: list[int], big: list[int]) -> int:
        small = sorted(small)
        big = sorted(big)
        p = 0
        for x in big:
            if p < len(small) and small[p] <= x:
                p += 1
        return p

    male_taller = [m for m in males if m > 0]
    male_shorter = [-m for m in males if m < 0]
    female_taller = [f for f in females if f > 0]
    female_shorter = [-f for f in females if f < 0]
    return pairs(male_taller, female_shorter) + pairs(female_taller, male_shorter)
