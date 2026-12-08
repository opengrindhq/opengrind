import re

RECORD = re.compile(r'[ \t\r\n]*\{[ \t\r\n]*"status"[ \t\r\n]*:[ \t\r\n]*"(success|failed)"[ \t\r\n]*\}[ \t\r\n]*')


def count_deployments(entries: list[str]) -> list[int]:
    counts = [0, 0, 0]
    for entry in entries:
        match = RECORD.fullmatch(entry)
        if match is None:
            counts[2] += 1
        elif match.group(1) == 'success':
            counts[0] += 1
        else:
            counts[1] += 1
    return counts
