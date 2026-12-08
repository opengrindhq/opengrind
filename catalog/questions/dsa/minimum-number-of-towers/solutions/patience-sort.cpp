#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTowers(vector<int>& arr) {
        vector<int> tops;
        for (int cube : arr) {
            auto it = upper_bound(tops.begin(), tops.end(), cube);
            if (it == tops.end()) tops.push_back(cube);
            else *it = cube;
        }
        return (int)tops.size();
    }
};
