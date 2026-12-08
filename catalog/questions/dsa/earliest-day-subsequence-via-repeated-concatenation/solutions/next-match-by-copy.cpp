#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestDay(string s, string t) {
        int n = s.size();
        vector<vector<int>> spots(26);
        for (int i = 0; i < n; i++) {
            spots[s[i] - 'a'].push_back(i);
        }
        long long cur = -1;
        for (char ch : t) {
            vector<int>& places = spots[ch - 'a'];
            if (places.empty()) {
                return -1;
            }
            long long base = cur + 1;
            long long copy = base / n;
            int r = (int)(base % n);
            auto it = lower_bound(places.begin(), places.end(), r);
            if (it != places.end()) {
                cur = copy * n + *it;
            } else {
                cur = (copy + 1) * n + places[0];
            }
        }
        return (int)(cur / n + 1);
    }
};
