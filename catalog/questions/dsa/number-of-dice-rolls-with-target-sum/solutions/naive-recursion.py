def num_rolls_to_target(n, k, target):
    MOD = 1_000_000_007

    def ways(dice_left, remaining):
        if dice_left == 0:
            return 1 if remaining == 0 else 0
        total = 0
        for face in range(1, k + 1):
            if face > remaining:
                break
            total += ways(dice_left - 1, remaining - face)
        return total % MOD

    return ways(n, target)
