import heapq


def max_transactions(amounts: list[int]) -> int:
    balance = 0
    kept = 0
    debits = []
    for amount in amounts:
        balance += amount
        kept += 1
        if amount < 0:
            heapq.heappush(debits, amount)
        if balance < 0:
            balance -= heapq.heappop(debits)
            kept -= 1
    return kept
