def sort_by_parity_slots(nums):
    result = list(nums)
    for even_slot in range(0, len(result), 2):
        if result[even_slot] % 2 == 1:
            odd_slot = 1  # start the search again from the first odd slot
            while result[odd_slot] % 2 == 1:
                odd_slot += 2
            result[even_slot], result[odd_slot] = result[odd_slot], result[even_slot]
    return result
