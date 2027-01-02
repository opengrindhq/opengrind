#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemovals(vector<int>& arr) {
        unordered_set<int> seen;
        for (int i = 0; i < (int)arr.size(); i++) {
            int value = arr[i];
            seen.insert(value); // adding a value that is already there changes nothing
        }
        return (int)arr.size() - (int)seen.size();
    }
};
