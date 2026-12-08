#include <vector>
#include <map>
#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    bool canReorderDoubled(vector<int>& arr) {
        map<int, int> count;
        for (int x : arr) count[x]++;
        vector<int> values;
        for (auto &entry : count) values.push_back(entry.first);
        sort(values.begin(), values.end(), [](int a, int b) { return abs(a) < abs(b); });
        for (int value : values) {
            if (count[value] == 0) continue;
            if (count[2 * value] < count[value]) return false;
            count[2 * value] -= count[value];
            count[value] = 0;
        }
        return true;
    }
};
