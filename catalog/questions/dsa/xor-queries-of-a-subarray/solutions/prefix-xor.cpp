#include <vector>
using namespace std;

class Solution {
public:
    vector<int> xorQueries(vector<int>& arr, vector<vector<int>>& queries) {
        // prefix[i] is the XOR of the values before position i.
        vector<int> prefix(arr.size() + 1, 0);
        for (size_t i = 0; i < arr.size(); i++) {
            prefix[i + 1] = prefix[i] ^ arr[i];
        }
        vector<int> answers;
        for (auto& query : queries) {
            answers.push_back(prefix[query[1] + 1] ^ prefix[query[0]]);
        }
        return answers;
    }
};
