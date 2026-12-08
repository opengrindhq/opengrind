#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortBiotonic(vector<int>& values) {
        int left = 0, right = (int)values.size() - 1;
        vector<int> out;
        out.reserve(values.size());
        while (left <= right) {
            if (values[left] <= values[right]) out.push_back(values[left++]);
            else out.push_back(values[right--]);
        }
        return out;
    }
};
