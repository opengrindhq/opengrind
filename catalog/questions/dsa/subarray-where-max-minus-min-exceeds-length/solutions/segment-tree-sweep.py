def find_subarray(arr: list[int]) -> list[int]:
    n = len(arr)
    size = 1
    while size < n:
        size *= 2
    neg = -10**15
    t = [neg] * (2 * size)
    d = [0] * (2 * size)

    def build(p):
        while p > 1:
            p >>= 1
            t[p] = max(t[2 * p], t[2 * p + 1]) + d[p]

    def add_range(lo, hi, v):
        l, r = lo + size, hi + size + 1
        l0, r0 = l, r - 1
        while l < r:
            if l & 1:
                t[l] += v
                d[l] += v
                l += 1
            if r & 1:
                r -= 1
                t[r] += v
                d[r] += v
            l >>= 1
            r >>= 1
        build(l0)
        build(r0)

    max_stack = []
    min_stack = []
    for r in range(n):
        v = arr[r]
        t[size + r] = r
        build(size + r)
        end, start = r - 1, r
        while max_stack and max_stack[-1][0] < v:
            w, s = max_stack.pop()
            add_range(s, end, v - w)
            end, start = s - 1, s
        max_stack.append((v, start))
        end, start = r - 1, r
        while min_stack and min_stack[-1][0] > v:
            w, s = min_stack.pop()
            add_range(s, end, w - v)
            end, start = s - 1, s
        min_stack.append((v, start))
        if t[1] > r + 1:
            mx = mn = v
            for l in range(r, -1, -1):
                mx = max(mx, arr[l])
                mn = min(mn, arr[l])
                if mx - mn > r - l + 1:
                    return [l + 1, r + 1]
    return [-1, -1]
