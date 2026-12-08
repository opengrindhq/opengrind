#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> jumpingNumbers(int n) {
        vector<int> result;
        deque<long long> queue;
        for (int d = 0; d <= 9; d++) queue.push_back(d);
        while (!queue.empty()) {
            long long x = queue.front();
            queue.pop_front();
            if (x > n) break;
            result.push_back((int)x);
            if (x == 0) continue;
            int last = (int)(x % 10);
            for (int d = last - 1; d <= last + 1; d += 2) {
                if (d < 0 || d > 9) continue;
                long long child = x * 10 + d;
                if (child <= n) queue.push_back(child);
            }
        }
        return result;
    }
};
