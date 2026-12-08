#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxMinIntervalScore(vector<int>& values) {
        int n = values.size();
        return {n, -n};
    }
};
