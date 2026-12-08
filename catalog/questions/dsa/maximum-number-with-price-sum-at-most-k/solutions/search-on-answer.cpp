#include <algorithm>
using namespace std;

class Solution {
public:
    long long findMaximumNumber(long long k, int x) {
        long long low = 0, high = 1LL << 53;
        while (low < high) {
            long long mid = low + (high - low + 1) / 2;
            if (totalPrice(mid, k, x) <= k) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }

    long long totalPrice(long long num, long long k, int x) {
        long long total = 0;
        for (int position = x; (1LL << (position - 1)) <= num; position += x) {
            long long half = 1LL << (position - 1);
            long long full = (num + 1) / (2 * half);
            long long rest = (num + 1) % (2 * half);
            total += full * half + max(0LL, rest - half);
            if (total > k) {
                return total;
            }
        }
        return total;
    }
};
