import heapq


def get_number_of_backlog_orders(orders: list[list[int]]) -> int:
    amount = []  # amount[i]: orders still open in batch i
    buy = []  # max-heap by price, as (-price, batch)
    sell = []  # min-heap by price, as (price, batch)
    for price, count, kind in orders:
        if kind == 0:
            while count and sell:
                best, i = sell[0]  # the cheapest sell
                if best > price:
                    break
                take = min(count, amount[i])
                count -= take
                amount[i] -= take
                if amount[i] == 0:
                    heapq.heappop(sell)
            if count:
                amount.append(count)
                heapq.heappush(buy, (-price, len(amount) - 1))
        else:
            while count and buy:
                best, i = -buy[0][0], buy[0][1]  # the highest buy
                if best < price:
                    break
                take = min(count, amount[i])
                count -= take
                amount[i] -= take
                if amount[i] == 0:
                    heapq.heappop(buy)
            if count:
                amount.append(count)
                heapq.heappush(sell, (price, len(amount) - 1))
    return sum(amount) % 1_000_000_007
