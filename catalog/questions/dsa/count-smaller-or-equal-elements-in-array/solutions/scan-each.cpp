#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmallerOrEqual(vector<int>& a, vector<int>& b) {
        vector<int> result;
        for (int x : a) {
            int count = 0;
            for (int value : b) {
                if (value <= x) {
                    count++;
                }
            }
            result.push_back(count);
        }
        return result;
    }
};
