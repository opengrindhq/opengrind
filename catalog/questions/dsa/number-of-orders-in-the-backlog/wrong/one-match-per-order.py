import heapq


def get_number_of_backlog_orders(orders: list[list[int]]) -> int:
    # Wrong on purpose: a batch matches the best opposite batch once, then the rest joins the backlog.
    amount = []
    buy = []
    sell = []
    for price, count, kind in orders:
        if kind == 0:
            if count and sell and sell[0][0] <= price:
                _, i = sell[0]
                take = min(count, amount[i])
                count -= take
                amount[i] -= take
                if amount[i] == 0:
                    heapq.heappop(sell)
            if count:
                amount.append(count)
                heapq.heappush(buy, (-price, len(amount) - 1))
        else:
            if count and buy and -buy[0][0] >= price:
                _, i = buy[0]
                take = min(count, amount[i])
                count -= take
                amount[i] -= take
                if amount[i] == 0:
                    heapq.heappop(buy)
            if count:
                amount.append(count)
                heapq.heappush(sell, (price, len(amount) - 1))
    return sum(amount) % 1_000_000_007
