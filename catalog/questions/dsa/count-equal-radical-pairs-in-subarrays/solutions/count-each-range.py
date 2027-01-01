def count_pairs(a: list[int], left: list[int], right: list[int]) -> list[int]:
    def radical(x: int) -> int:
        r, p = 1, 2
        while p * p <= x:
            if x % p == 0:
                r *= p
                while x % p == 0:
                    x //= p
            p += 1
        return r * x if x > 1 else r

    rads = [radical(x) for x in a]
    answers = []
    for q in range(len(left)):
        cnt: dict[int, int] = {}
        total = 0
        for i in range(left[q], right[q] + 1):
            rad = rads[i]
            same = cnt.get(rad, 0)
            total += same
            cnt[rad] = same + 1
        answers.append(total)
    return answers
