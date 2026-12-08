#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxKIndexes(vector<int>& arr, int k) {
        set<int> distinct(arr.begin(), arr.end());
        set<int> top;
        auto it = distinct.rbegin();
        for (int i = 0; i < k; i++) {
            top.insert(*it);
            ++it;
        }
        vector<int> res;
        for (int i = 0; i < (int)arr.size(); i++) {
            if (top.count(arr[i])) res.push_back(i);
        }
        return res;
    }
};
