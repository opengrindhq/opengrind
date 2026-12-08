#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findXSum(vector<int>& nums, int k, int x) {
        vector<int> answer;
        for (int start = 0; start + k <= (int)nums.size(); start++) {
            map<int, int> counts;
            for (int i = start; i < start + k; i++) {
                counts[nums[i]]++;
            }
            vector<pair<int, int>> ranked(counts.begin(), counts.end());  // (value, count)
            sort(ranked.begin(), ranked.end(), [](const pair<int, int>& a, const pair<int, int>& b) {
                if (a.second != b.second) {
                    return a.second > b.second;
                }
                return a.first > b.first;
            });
            int total = 0;
            for (int i = 0; i < x && i < (int)ranked.size(); i++) {
                total += ranked[i].first * ranked[i].second;
            }
            answer.push_back(total);
        }
        return answer;
    }
};
