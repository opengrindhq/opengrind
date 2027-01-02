#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPositions(vector<int>& a, vector<int>& b) {
        int n = b.size();
        vector<int> where(n + 1, 0);
        for (int j = 0; j < n; j++) {
            int value = b[j];
            int position = j + 1;
            where[value] = position;
        }
        vector<int> result;
        for (int wanted : a) {
            int answer = where[wanted];
            result.push_back(answer);
        }
        return result;
    }
};
