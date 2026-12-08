#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> splitCircular(vector<int>& values) {
        int half = values.size() / 2;
        return {vector<int>(values.begin(), values.begin() + half), vector<int>(values.begin() + half, values.end())};
    }
};
