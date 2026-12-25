#include <vector>
#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    bool canReorderDoubled(vector<int>& arr) {
        vector<int> order = arr;
        sort(order.begin(), order.end(), [](int a, int b) { return abs(a) < abs(b); });
        vector<int> rest = order;
        while (!rest.empty()) {
            int small = rest.front();
            rest.erase(rest.begin());
            int twice = 2 * small;
            auto found = find(rest.begin(), rest.end(), twice);
            if (found == rest.end()) return false;
            rest.erase(found);
        }
        return true;
    }
};
