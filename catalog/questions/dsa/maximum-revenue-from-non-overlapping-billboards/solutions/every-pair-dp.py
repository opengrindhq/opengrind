def max_revenue(m, billboards, revenue, x):
    order = sorted(range(len(billboards)), key=lambda i: billboards[i])
    pos = [billboards[i] for i in order]
    rev = [revenue[i] for i in order]
    n = len(pos)
    end = [0] * n  # end[i] = best total whose last chosen site is i
    for i in range(n):
        prev = 0
        for j in range(i):
            if pos[i] - pos[j] >= x and end[j] > prev:
                prev = end[j]
        end[i] = rev[i] + prev
    return max(end)
