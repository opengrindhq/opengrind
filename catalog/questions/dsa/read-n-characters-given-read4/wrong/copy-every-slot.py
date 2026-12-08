class Solution:
    def read(self, buf, n):
        total = 0
        chunk = [""] * 4
        while total < n:
            if read4(chunk) == 0:
                break
            for j in range(4):
                if total == n:
                    break
                buf[total] = chunk[j]
                total += 1
        return total
