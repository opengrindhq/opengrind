from itertools import combinations


def restore_ip_addresses(s: str) -> list[str]:
    def valid(part: str) -> bool:
        return 1 <= len(part) <= 3 and (part == "0" or (part[0] != "0" and int(part) <= 255))

    answers = []
    for cuts in combinations(range(1, len(s)), 3):
        bounds = (0, *cuts, len(s))
        parts = [s[bounds[i]:bounds[i + 1]] for i in range(4)]
        if all(valid(part) for part in parts):
            answers.append(".".join(parts))
    return answers
