BIG = float("inf")


def min_cost_good_caption(caption):
    def finish(rest):
        # The cheapest good text for `rest`, as (cost, text). The first in dictionary order wins a tie.
        if not rest:
            return 0, ""
        best, best_text = BIG, ""
        for size in range(3, len(rest) + 1):
            left = len(rest) - size
            if left == 1 or left == 2:
                continue  # too few letters left to make a run
            letter = sorted(rest[:size])[(size - 1) // 2]  # the middle letter is the cheapest to match
            price = sum([abs(ord(ch) - ord(letter)) for ch in rest[:size]])
            block = letter * size
            later, tail = finish(rest[size:])
            total, text = price + later, block + tail
            if total < best or (total == best and text < best_text):
                best, best_text = total, text
        return best, best_text

    return finish(caption)[1]
