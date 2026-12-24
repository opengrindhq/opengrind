from itertools import combinations


def restore_ip_addresses(s: str) -> list[str]:
    def valid(part: str) -> bool:
        return 1 <= len(part) <= 3 and (part == "0" or (part[0] != "0" and int(part) <= 255))

    answers = []
    for first, second, third in combinations(range(1, len(s)), 3):
        parts = [s[:first], s[first:second], s[second:third], s[third:]]
        broken = [part for part in parts if not valid(part)]  # the parts that break a rule
        if not broken:
            answers.append(".".join(parts))
    return answers
