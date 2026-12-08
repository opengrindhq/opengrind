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
            if (query[0] == 1) {
                int l = query[1], r = query[2];
                answer.push_back(r - l < 2 ? 0 : prefix(r - 1) - prefix(l));
            } else {
                int index = query[1];
                values[index] = query[2];
                for (int i = index - 1; i <= index + 1; i++) {
                    if (i > 0 && i < n - 1) {
                        int now = isPeak(i) ? 1 : 0;
                        if (now != flags[i]) {
                            add(i, now ? 1 : -1);
                            flags[i] = now;
                        }
                    }
                }
            }
        }
        return answer;
    }
};
