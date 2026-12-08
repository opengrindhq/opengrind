#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasTriplet(vector<int>& arr) {
        unordered_set<int> values(arr.begin(), arr.end());
        int n = arr.size();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (values.count(arr[i] + arr[j])) return true;
        return false;
    }
};
