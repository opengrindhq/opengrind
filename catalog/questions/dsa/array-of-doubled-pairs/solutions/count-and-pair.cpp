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
        // Smallest size first: no value left is small enough to have this one as its double.
        sort(values.begin(), values.end(), [](int a, int b) { return abs(a) < abs(b); });
        for (int value : values) {
            int copies = count[value];
            if (copies == 0) continue;
            int twice = 2 * value;
            int doubles = count[twice];
            if (doubles < copies) return false;
            count[twice] = doubles - copies;
            count[value] = 0;
        }
        return true;
    }
};
