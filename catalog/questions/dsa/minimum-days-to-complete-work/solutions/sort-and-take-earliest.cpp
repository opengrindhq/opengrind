#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<int>& day1, vector<int>& day2) {
        vector<pair<int, int>> works;
        for (size_t i = 0; i < day1.size(); i++) works.push_back({day1[i], day2[i]});
        sort(works.begin(), works.end());
        int prev = 0;
        for (auto& w : works) prev = w.second >= prev ? w.second : w.first;
        return prev;
    }
};
