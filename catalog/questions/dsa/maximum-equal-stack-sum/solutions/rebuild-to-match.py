def max_equal_sum(stack1: list[int], stack2: list[int], stack3: list[int]) -> int:
    best = 0
    total1 = 0
    for item1 in stack1:
        total1 += item1
        # Build the other two up from the bottom until they reach total1.
        total2 = kept2 = 0
        while kept2 < len(stack2) and total2 < total1:
            total2 += stack2[kept2]
            kept2 += 1
        total3 = kept3 = 0
        while kept3 < len(stack3) and total3 < total1:
            total3 += stack3[kept3]
            kept3 += 1
        if total2 == total1 and total3 == total1:
            best = total1
    return best
