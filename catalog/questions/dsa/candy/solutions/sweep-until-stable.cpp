#include <vector>
using namespace std;

class Solution {
public:
    int candy(vector<int>& ratings) {
        int n = ratings.size();
        vector<int> c(n, 1);
        bool changed = true;
        while (changed) {
            changed = false;
            for (int i = 0; i < n; i++) {
                if (i > 0 && ratings[i] > ratings[i - 1] && c[i] <= c[i - 1]) {
                    c[i] = c[i - 1] + 1;
                    changed = true;
                }
                if (i < n - 1 && ratings[i] > ratings[i + 1] && c[i] <= c[i + 1]) {
                    c[i] = c[i + 1] + 1;
                    changed = true;
                }
            }
        }
        int total = 0;
        for (int count : c) total += count;
        return total;
    }
};
