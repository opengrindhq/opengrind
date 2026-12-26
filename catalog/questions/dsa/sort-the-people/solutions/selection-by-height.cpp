#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<string> sortPeople(vector<string>& names, vector<int>& heights) {
        vector<int> remaining;  // the positions of the people not placed yet
        for (size_t i = 0; i < names.size(); i++) remaining.push_back(i);
        vector<string> result;
        while (!remaining.empty()) {
            int tallest = remaining[0];
            for (int i : remaining) {
                if (heights[i] > heights[tallest]) tallest = i;
            }
            remaining.erase(find(remaining.begin(), remaining.end(), tallest));
            result.push_back(names[tallest]);
        }
        return result;
    }
};
