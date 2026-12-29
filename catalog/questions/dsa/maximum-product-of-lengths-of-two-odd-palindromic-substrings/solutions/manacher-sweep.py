from collections import deque


def max_product(s: str) -> int:
    n = len(s)

    def best_prefix(text: str) -> list[int]:
        # best_prefix[e]: the longest odd palindrome lying entirely inside text[0..e]
        m = len(text)
        # spread[c]: how many odd palindromes are centred at c. The longest covers spread[c] - 1 letters on each side.
        spread = [0] * m
        # text[lo..hi]: the palindrome found so far that ends furthest right
        lo, hi = 0, -1
        for i in range(m):
            known = 1
            if i <= hi:
                mirror = lo + hi - i
                copied, room = spread[mirror], hi - i + 1
                known = min(copied, room)
            k = known
            while i - k >= 0 and i + k < m and text[i - k] == text[i + k]:
                k += 1
            spread[i] = k
            first, last = i - k + 1, i + k - 1
            if last > hi:
                lo, hi = first, last

        # reach[c]: the last place that a palindrome centred at c covers
        reach = [c + spread[c] - 1 for c in range(m)]
        # The smallest centre that still reaches e gives the longest palindrome ending at e.
        window = deque()
        out = []
        for e in range(m):
            window.append(e)
            while reach[window[0]] < e:
                window.popleft()
            center = window[0]
            start = 2 * center - e
            length = e - start + 1
            top = max(out[-1], length) if out else length
            out.append(top)
        return out

    left = best_prefix(s)
    right = best_prefix(s[::-1])
    best = 0
    for j in range(n - 1):
        # The first piece stays in s[0..j]. The second stays in s[j+1..n-1], the first n - 1 - j letters read backwards.
        back = n - 2 - j
        product = left[j] * right[back]
        best = max(best, product)
    return best
