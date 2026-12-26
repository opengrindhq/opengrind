#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> indexParityGaps(vector<int>& arr) {
        vector<int> running(2, 0);
        bool seen[2] = {false, false};
        for (int i = 0; i < (int)arr.size(); i++) {
            int p = i % 2;
            if (!seen[p]) {
                running[p] = arr[i];
                seen[p] = true;
            } else {
                running[p] = abs(running[p] - arr[i]);
            }
        }
        return running;
    }
};
