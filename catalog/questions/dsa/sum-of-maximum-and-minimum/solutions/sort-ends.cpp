#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int sumMaxMin(vector<int>& arr) {
        vector<int> s = arr;
        sort(s.begin(), s.end());
        return s.front() + s.back();
    }
};
