#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<string> sortPeople(vector<string>& names, vector<int>& heights) {
        vector<pair<int, string>> pairs;
        for (size_t i = 0; i < names.size(); i++) pairs.push_back({heights[i], names[i]});
        // The height decides the place, and the name moves with it.
        sort(pairs.begin(), pairs.end(), [](const pair<int, string>& a, const pair<int, string>& b) { return a.first > b.first; });
        vector<string> result;
        for (const auto& person : pairs) result.push_back(person.second);
        return result;
    }
};
