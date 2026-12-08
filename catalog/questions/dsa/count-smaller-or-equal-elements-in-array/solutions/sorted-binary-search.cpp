#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmallerOrEqual(vector<int>& a, vector<int>& b) {
        vector<int> sortedB(b);
        sort(sortedB.begin(), sortedB.end());
        vector<int> result;
        result.reserve(a.size());
        for (int x : a) {
            result.push_back((int)(upper_bound(sortedB.begin(), sortedB.end(), x) - sortedB.begin()));
        }
        return result;
    }
};
