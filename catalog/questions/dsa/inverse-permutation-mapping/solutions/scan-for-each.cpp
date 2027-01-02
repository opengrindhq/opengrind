#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPositions(vector<int>& a, vector<int>& b) {
        vector<int> result;
        for (int value : a) {
            int j = 0;
            while (b[j] != value) j++;
            int position = j + 1;
            result.push_back(position);
        }
        return result;
    }
};
