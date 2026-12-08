#include <vector>
using namespace std;

class Solution {
public:
    int findJudge(int n, vector<vector<int>>& trust) {
        vector<int> trustsGiven(n + 1, 0), trustsReceived(n + 1, 0);
        for (auto& pair : trust) {
            trustsGiven[pair[0]]++;
            trustsReceived[pair[1]]++;
        }
        for (int person = 1; person <= n; person++) {
            if (trustsGiven[person] == 0 && trustsReceived[person] == n - 1) return person;
        }
        return -1;
    }
};
