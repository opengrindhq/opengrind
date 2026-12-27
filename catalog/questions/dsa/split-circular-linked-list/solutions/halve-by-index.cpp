#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> splitCircular(vector<int>& values) {
        int half = values.size() / 2;
        vector<int> first;
        vector<int> second;
        for (int i = 0; i < (int)values.size(); i++) {
            int value = values[i];
            if (i < half) {
                first.push_back(value);
            } else {
                second.push_back(value);
            }
        }
        return {first, second};
    }
};
