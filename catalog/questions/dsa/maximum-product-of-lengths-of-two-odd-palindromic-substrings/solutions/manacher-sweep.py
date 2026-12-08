from collections import deque


def max_product(s: str) -> int:
    n = len(s)

    def best_prefix(text: str) -> list[int]:
        # best_prefix[i]: longest odd palindrome lying entirely inside text[0..i]
        m = len(text)
        spread = [0] * m  # Manacher: spread[c] odd palindromes are centred at c, the longest has radius spread[c] - 1
        lo, hi = 0, -1
        for i in range(m):
            k = 1 if i > hi else min(spread[lo + hi - i], hi - i + 1)
            while i - k >= 0 and i + k < m and text[i - k] == text[i + k]:
                k += 1
            spread[i] = k
            if i + k - 1 > hi:
                lo, hi = i - k + 1, i + k - 1
        # reach[c]: the last index the palindrome centred at c covers
        reach = [c + spread[c] - 1 for c in range(m)]
        # The smallest centre that still reaches e gives the longest palindrome ending at e.
        window = deque()
        out, top = [], 0
        for e in range(m):
            window.append(e)
            while reach[window[0]] < e:
                window.popleft()
            top = max(top, 2 * (e - window[0]) + 1)
            out.append(top)
        return out

    left = best_prefix(s)
    right = best_prefix(s[::-1])
    # Cut after index j: left side is s[0..j], right side is s[j+1..n-1], read backwards in the reversed string.
    return max(left[j] * right[n - 2 - j] for j in range(n - 1))
