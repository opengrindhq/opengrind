#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> splitTeamsEqually(vector<int>& numbers) {
        vector<bool> result;
        for (int n : numbers) {
            result.push_back(n % 2 == 0 && n % 4 != 0);
        }
        return result;
    }
};
