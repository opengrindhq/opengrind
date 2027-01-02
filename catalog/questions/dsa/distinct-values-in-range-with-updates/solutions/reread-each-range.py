def distinct_in_ranges(nums: list[int], ops: list[list[int]]) -> list[int]:
    arr = [0] + nums  # positions start at 1, so slot 0 is unused
    answers: list[int] = []
    for op in ops:
        if op[0] == 1:
            l, r = op[1], op[2]
            seen = set(arr[l:r + 1])
            distinct = len(seen)
            answers.append(distinct)
        else:
            p, new_val = op[1], op[2]
            arr[p] = new_val
    return answers
