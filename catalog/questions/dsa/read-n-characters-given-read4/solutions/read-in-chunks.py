class Solution:
    def read(self, buf, n):
        total = 0
        chunk = [""] * 4
        while total < n:
            count = read4(chunk)
            if count == 0:
                break
            take = min(count, n - total)
            for j in range(take):
                buf[total + j] = chunk[j]
            total += take
        return total
