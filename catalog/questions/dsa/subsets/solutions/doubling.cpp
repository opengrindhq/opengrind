#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> subsets(vector<int>& nums) {
        vector<vector<int>> result = {{}};
        for (int num : nums) {
            vector<vector<int>> copies = result;
            for (vector<int>& subset : copies) {
                subset.push_back(num);
            }
            result.insert(result.end(), copies.begin(), copies.end());
        }
        return result;
    }
};
