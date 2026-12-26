#include <algorithm>
#include <functional>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumSum(vector<int>& nums) {
        map<int, vector<int>> topTwo;
        int answer = -1;
        for (int x : nums) {
            int s = 0;
            for (int v = x; v > 0; v /= 10) s += v % 10;
            vector<int>& group = topTwo[s];
            group.push_back(x);
            sort(group.begin(), group.end(), greater<int>());
            if (group.size() > 2) group.pop_back();  // a better pair never needs the smallest of three
            if (group.size() == 2) {
                int total = group[0] + group[1];
                answer = max(answer, total);
            }
        }
        return answer;
    }
};
