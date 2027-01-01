def count_triples(strings: list[str]) -> int:
    letters = {"c", "a", "k", "e", "s"}
    n = len(strings)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                # [:1] gives "" for an empty name, which is not one of the letters
                first, second, third = strings[i][:1], strings[j][:1], strings[k][:1]
                different = first != second and first != third and second != third
                fits = different and first in letters and second in letters and third in letters
                if fits:
                    total += 1
    return total
