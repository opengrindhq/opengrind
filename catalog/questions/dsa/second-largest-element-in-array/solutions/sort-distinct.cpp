#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int secondLargest(vector<int>& arr) {
        vector<int> distinct(arr);
        sort(distinct.begin(), distinct.end());
        distinct.erase(unique(distinct.begin(), distinct.end()), distinct.end());
        return distinct.size() >= 2 ? distinct[distinct.size() - 2] : -1;
    }
};
