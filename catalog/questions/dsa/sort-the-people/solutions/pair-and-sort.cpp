#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<string> sortPeople(vector<string>& names, vector<int>& heights) {
        vector<int> order(names.size());
        for (size_t i = 0; i < order.size(); i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return heights[a] > heights[b]; });
        vector<string> result;
        for (int i : order) result.push_back(names[i]);
        return result;
    }
};
