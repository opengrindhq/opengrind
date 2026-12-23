def find_maximized_capital(k, w, profits, capital):
    n = len(profits)
    done = [False] * n
    cash = w
    for _ in range(k):
        best = -1  # position of the most profitable project the cash covers
        for i in range(n):
            if not done[i] and capital[i] <= cash and (best == -1 or profits[i] > profits[best]):
                best = i
        if best == -1:
            break
        done[best] = True
        cash += profits[best]
    return cash
