#include <algorithm>
#include <functional>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxKIndexes(vector<int>& arr, int k) {
        unordered_set<int> distinct(arr.begin(), arr.end());
        vector<int> ordered(distinct.begin(), distinct.end());
        sort(ordered.begin(), ordered.end(), greater<int>());
        unordered_set<int> top(ordered.begin(), ordered.begin() + k);
        vector<int> res;
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            if (top.count(value)) res.push_back(i);
        }
        return res;
    }
};
