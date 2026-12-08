#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeAlternate(vector<int>& arr) {
        int low = 0, high = (int)arr.size() - 1;
        vector<int> out;
        bool takeHigh = true;
        while (low <= high) {
            if (takeHigh) out.push_back(arr[high--]);
            else out.push_back(arr[low++]);
            takeHigh = !takeHigh;
        }
        return out;
    }
};
