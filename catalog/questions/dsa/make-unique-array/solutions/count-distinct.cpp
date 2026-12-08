#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemovals(vector<int>& arr) {
        unordered_set<int> seen(arr.begin(), arr.end());
        return (int)arr.size() - (int)seen.size();
    }
};
