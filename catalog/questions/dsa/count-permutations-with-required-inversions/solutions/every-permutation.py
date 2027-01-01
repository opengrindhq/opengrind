from itertools import permutations


def number_of_permutations(n: int, requirements: list[list[int]]) -> int:
    count = 0
    for perm in permutations(range(n)):
        # so_far[i] is how many inversions the values up to position i have.
        so_far = []
        inversions = 0
        for i in range(n):
            for j in range(i):
                if perm[j] > perm[i]:
                    inversions += 1
            so_far.append(inversions)
        fits = True
        for end, cnt in requirements:
            if so_far[end] != cnt:
                fits = False
        if fits:
            count += 1
    return count % (10**9 + 7)
