def smallest_from_each(s):
    n = len(s)
    smallest = ["{"] * (n + 1)
    for j in range(n - 1, -1, -1):
        later = smallest[j + 1]
        smallest[j] = min(s[j], later)
    return smallest


def robot_with_string(s):
    # Wrong on purpose: a held letter goes out only when it is strictly smaller than everything still to come.
    suffix_min = smallest_from_each(s)
    holding = []
    paper = []
    for i, letter in enumerate(s):
        smallest_left = suffix_min[i + 1]
        holding.append(letter)
        while holding and holding[-1] < smallest_left:
            paper.append(holding.pop())
    return "".join(paper)
