#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canBeEqual(vector<int>& target, vector<int>& arr) {
        map<int, int> balance;
        for (int value : target) balance[value]++;
        for (int value : arr) balance[value]--;
        for (auto& entry : balance) {
            if (entry.second != 0) return false;
        }
        return true;
    }
};
