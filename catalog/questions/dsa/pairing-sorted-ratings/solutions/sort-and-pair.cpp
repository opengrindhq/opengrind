#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pairRatings(vector<int>& ratings) {
        int n = ratings.size();
        vector<vector<int>> out;
        if (n % 2 == 1) {
            out.push_back({-1});
            return out;
        }
        vector<int> s = ratings;
        sort(s.begin(), s.end());
        for (int i = 0; i < n; i += 2) out.push_back({s[i], s[i + 1]});
        return out;
    }
};
