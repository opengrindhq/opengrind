#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctReport(vector<int>& nums) {
        unordered_set<int> seen;
        for (int x : nums) {
            seen.insert(x);  // a repeat changes nothing
        }
        vector<int> distinct(seen.begin(), seen.end());
        sort(distinct.begin(), distinct.end());
        int count = distinct.size();
        vector<int> report = {count};
        report.insert(report.end(), distinct.begin(), distinct.end());
        return report;
    }
};
