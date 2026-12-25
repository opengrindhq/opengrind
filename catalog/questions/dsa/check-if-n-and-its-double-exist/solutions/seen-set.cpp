#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkIfExist(vector<int>& arr) {
        unordered_set<int> seen;
        for (int i = 0; i < (int)arr.size(); i++) {
            int x = arr[i];
            int twice = 2 * x;
            bool even = x % 2 == 0;
            int half = x / 2; // only a real half when x is even
            if (seen.count(twice) || (even && seen.count(half))) return true;
            seen.insert(x); // added after asking, so x can't find itself
        }
        return false;
    }
};
