def largest_window_string(s: str) -> str:
    def best(window: str) -> str:
        # Largest string that can be built from a window that isn't empty.
        top = max(window)
        result = ''
        for i in range(len(window)):
            if window[i] != top:
                continue
            rest = ''
            for side in ('left', 'right'):
                kept = window[:i] if side == 'left' else window[i + 1:]
                if kept:
                    rest = max(rest, best(kept))
            candidate = top + rest
            if candidate > result:
                result = candidate
        return result

    answer = best(s) if s else ''
    return answer
