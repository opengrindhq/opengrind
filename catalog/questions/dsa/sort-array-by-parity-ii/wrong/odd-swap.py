def sort_by_parity_slots(nums):
    # Wrong on purpose: exchanges with the next odd index without checking that it holds an even value.
    result = list(nums)
    odd_slot = 1
    for even_slot in range(0, len(result), 2):
        if result[even_slot] % 2 == 1:
            result[even_slot], result[odd_slot] = result[odd_slot], result[even_slot]
            odd_slot += 2
    return result
