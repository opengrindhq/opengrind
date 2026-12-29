def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    answer = []
    for start in range(len(nums) - k + 1):
        window = nums[start:start + k]
        kept = []
        total = 0
        for pick in range(x):
            copies = [0] * k
            best = 0
            most = 0
            for i in range(k):
                if window[i] in kept:
                    continue
                for other in window:
                    if other == window[i]:
                        copies[i] += 1
                # More copies win; on a tie, the bigger value wins.
                if copies[i] > most or (copies[i] == most and window[i] > best):
                    best = window[i]
                    most = copies[i]
            if most == 0:
                break  # every value is kept already
            kept.append(best)
            total += best * most
        answer.append(total)
    return answer
