#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> moveAndRead(vector<int>& values, vector<vector<int>>& queries) {
        vector<int> arr = values;
        vector<int> answers;
        for (auto& q : queries) {
            if (q[0] == 1) {
                arr.erase(find(arr.begin(), arr.end(), q[1]));
                auto target = find(arr.begin(), arr.end(), q[2]);
                arr.insert(target, q[1]);
            } else {
                answers.push_back(arr[q[1]]);
            }
        }
        return answers;
    }
};
