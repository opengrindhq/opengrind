#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBeEqual(vector<int>& target, vector<int>& arr) {
        unordered_map<int, int> balance;
        for (int value : target) {
            int count = balance[value] + 1;
            balance[value] = count;
        }
        for (int value : arr) {
            int count = balance[value] - 1;
            balance[value] = count;
        }
        for (auto& entry : balance) {
            if (entry.second != 0) return false;
        }
        return true;
    }
};
