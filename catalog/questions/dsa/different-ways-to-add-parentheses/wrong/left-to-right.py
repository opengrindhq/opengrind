import re


def diff_ways_to_compute(expression: str) -> list[int]:
    # Wrong on purpose: applies the operators strictly from left to right, so only one value comes out.
    tokens = re.findall(r"\d+|[+\-*]", expression)
    result = int(tokens[0])
    for i in range(1, len(tokens), 2):
        op, num = tokens[i], int(tokens[i + 1])
        if op == "+":
            result += num
        elif op == "-":
            result -= num
        else:
            result *= num
    return [result]
