def max_and_sum(nums: list[int], num_slots: int) -> int:
    count = [0] * (num_slots + 1)  # how many numbers each slot holds

    # The best final score when the numbers before i are placed and have scored total.
    def place(i, total):
        if i == len(nums):
            return total
        x = nums[i]
        best = -1
        for slot in range(1, num_slots + 1):
            if count[slot] < 2:
                gain = x & slot
                count[slot] += 1
                best = max(best, place(i + 1, total + gain))
                count[slot] -= 1
        return best

    return place(0, 0)
