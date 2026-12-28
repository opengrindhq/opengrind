#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countOfPeaks(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        vector<int> values = nums;
        vector<int> flags(n, 0);
        vector<int> tree(n + 1, 0);

        auto isPeak = [&](int i) { return values[i - 1] < values[i] && values[i] > values[i + 1]; };
        auto add = [&](int pos, int delta) {
            for (int i = pos + 1; i <= n; i += i & -i) {
                tree[i] += delta;
            }
        };
        auto prefix = [&](int pos) {
            int total = 0;
            for (int i = pos + 1; i > 0; i -= i & -i) {
                total += tree[i];
            }
            return total;
        };

        for (int i = 1; i < n - 1; i++) {
            if (isPeak(i)) {
                flags[i] = 1;
                add(i, 1);
            }
        }

        vector<int> answer;
        for (vector<int>& query : queries) {
            int kind = query[0], a = query[1], b = query[2];
            if (kind == 1) {
                int count = 0;
                // With no index strictly inside the range, there is nothing to count.
                if (b - a >= 2) {
                    int upToEnd = prefix(b - 1);
                    int upToStart = prefix(a);
                    count = upToEnd - upToStart;
                }
                answer.push_back(count);
            } else {
                values[a] = b;
                // Only the changed index and its two neighbours can change status.
                for (int i = a - 1; i <= a + 1; i++) {
                    if (i > 0 && i < n - 1) {
                        int now = isPeak(i) ? 1 : 0;
                        int change = now - flags[i];
                        if (change != 0) {
                            flags[i] = now;
                            add(i, change);
                        }
                    }
                }
            }
        }
        return answer;
    }
};
