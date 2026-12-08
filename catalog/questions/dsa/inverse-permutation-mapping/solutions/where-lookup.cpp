#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPositions(vector<int>& a, vector<int>& b) {
        int n = b.size();
        vector<int> where(n + 1, 0);
        for (int j = 0; j < n; j++) where[b[j]] = j + 1;
        vector<int> result;
        result.reserve(a.size());
        for (int value : a) result.push_back(where[value]);
        return result;
    }
};
