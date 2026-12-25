#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countEqualSubarrays(vector<int>& arr) {
        unordered_map<int, int> seen;
        seen[0] = 1;
        int balance = 0;
        int count = 0;
        for (int x : arr) {
            balance += (x == 1) ? 1 : -1;
            int before = seen[balance];  // earlier points with this balance
            count += before;
            seen[balance] = before + 1;
        }
        return count;
    }
};
