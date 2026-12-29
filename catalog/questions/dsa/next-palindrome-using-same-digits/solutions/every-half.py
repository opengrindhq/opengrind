def build(front, rest, halves):
    if not rest:
        halves.append(front)
        return
    for digit in sorted(set(rest)):
        build(front + digit, rest.replace(digit, '', 1), halves)


def next_palindrome(s: str) -> str:
    n = len(s)
    m = n // 2
    middle = s[m:m + 1] if n % 2 else ''
    halves = []
    build('', s[:m], halves)
    for half in halves:
        made = half + middle + half[::-1]
        if made > s:
            return made
    return ''
