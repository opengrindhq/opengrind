def stone_game_vii(stones: list[int]) -> int:
    def best(left: int, right: int, total: int) -> int:
        # The best gap for the player to move on stones[left..right], which add up to total.
        if left == right:
            return 0
        # A turn scores what is left after it. Then the other player moves first on that.
        score_left = total - stones[left]
        after_left = best(left + 1, right, score_left)
        take_left = score_left - after_left
        score_right = total - stones[right]
        after_right = best(left, right - 1, score_right)
        take_right = score_right - after_right
        gap = max(take_left, take_right)
        return gap

    return best(0, len(stones) - 1, sum(stones))
