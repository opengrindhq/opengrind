#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int greatestProductPair(vector<int>& arr) {
        map<int, int> count;
        for (int v : arr) count[v]++;
        vector<int> values;
        for (auto& p : count) values.push_back(p.first);
        sort(values.rbegin(), values.rend());
        for (int x : values) {
            for (int a = 1; a * a <= x; a++) {
                if (x % a != 0) continue;
                int b = x / a;
                if (a == b) {
                    if (count.count(a) && count[a] >= 2) return x;
                } else if (count.count(a) && count.count(b)) {
                    return x;
                }
            }
        }
        return -1;
    }
};
