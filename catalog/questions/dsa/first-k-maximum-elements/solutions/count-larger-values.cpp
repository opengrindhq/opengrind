#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxKIndexes(vector<int>& arr, int k) {
        vector<int> res;
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            unordered_set<int> larger;
            for (int other : arr) {
                if (other > value) larger.insert(other);
            }
            if ((int)larger.size() < k) res.push_back(i);
        }
        return res;
    }
};
