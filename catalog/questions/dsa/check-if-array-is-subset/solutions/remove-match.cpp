#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool isSubset(vector<int>& arr1, vector<int>& arr2) {
        vector<int> pool(arr1);  // the copies nobody has used yet
        for (int value : arr2) {
            auto place = find(pool.begin(), pool.end(), value);
            if (place == pool.end()) {
                return false;  // no copy of this value is left
            }
            pool.erase(place);  // used: it can't match another value
        }
        return true;
    }
};
