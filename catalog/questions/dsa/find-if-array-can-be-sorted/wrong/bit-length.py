def can_sort_array(nums: list[int]) -> bool:
    # Wrong on purpose: splits by the number of binary digits instead of by the count of set bits.
    result: list[int] = []
    run: list[int] = []
    run_key = None
    for x in nums:
        key = x.bit_length()
        if run and key != run_key:
            result.extend(sorted(run))
            run = []
        run_key = key
        run.append(x)
    result.extend(sorted(run))
    return all(result[i] <= result[i + 1] for i in range(len(result) - 1))
