#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int getKth(int lo, int hi, int k) {
        auto power = [](long long x) {
            int steps = 0;
            while (x != 1) {
                x = x % 2 == 0 ? x / 2 : 3 * x + 1;
                steps++;
            }
            return steps;
        };
        vector<pair<int, int>> items;  // (power, number)
        for (int x = lo; x <= hi; x++) {
            int steps = power(x);
            items.push_back({steps, x});
        }
        sort(items.begin(), items.end());  // by power, then by number
        return items[k - 1].second;
    }
};
